using System;
using System.Collections.Generic;
using System.Linq;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Cursors;
using Recreo.Data;
using Recreo.Progress;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Recreo.Town
{
    /// The walkable town (28 Nov 2026): tap (or click) anywhere on the street and the player walks there; tap a spot's
    /// name chip (D91), or litter and the player walks to it and its card opens; Enter on the card loads that spot's level (or
    /// Challenge at the recycling corner). Spots are dirty until their level's goal is reached (TownRules), so the town
    /// visibly gets cleaner as the player sorts well. Built by TownInstaller each time the town screen opens.
    public class TownController : IDisposable
    {
        const float RestSeconds = 5f;

        readonly TownHudView hud;
        readonly TownPlayerView player;
        readonly IReadOnlyList<TownSpotView> spots;
        readonly Camera townCamera;
        readonly LayerMask tapMask;
        readonly IMenuScreens screens;
        readonly ISceneLoader scenes;
        readonly JourneyRoute route;
        readonly IPersonalBestStore bests;
        readonly IChallengeBestStore challengeBest;
        readonly ILocalizationService text;
        readonly TownConfig config;
        readonly int lastLevelNumber;
        readonly TownPathView path;
        readonly TapRipplePool ripples;
        readonly ICursorService cursor;
        readonly TownSeatView seat;
        readonly TownAmyView amy;
        readonly bool journeyFinished;
        readonly TalkController talk;
        readonly List<TownSpotView> playOrder;
        readonly List<SpotState> playStates = new();
        readonly List<RaycastResult> uiHits = new();
        readonly List<(TownSpotChipView chip, Action handler)> chipHandlers = new();

        TownSpotView target;
        bool toSeat, toAmy, talkedToAmy;
        float seatedFor;
        TownSpotView cardSpot;

        public TownController(TownHudView hud, TownPlayerView player, IReadOnlyList<TownSpotView> spots, Camera townCamera,
            LayerMask tapMask, IMenuScreens screens, ISceneLoader scenes, JourneyRoute route, IPersonalBestStore bests,
            IChallengeBestStore challengeBest, ILocalizationService text, TownConfig config, TownPathView path = null,
            TapRipplePool ripples = null, ICursorService cursor = null, TownSeatView seat = null,
            TownAmyView amy = null, TalkController talk = null, bool journeyFinished = false)
        {
            this.seat = seat;
            this.amy = talk != null ? amy : null;
            this.talk = talk;
            this.journeyFinished = journeyFinished;
            this.path = path;
            this.ripples = ripples;
            this.cursor = cursor;
            this.hud = hud;
            this.player = player;
            this.spots = spots;
            this.townCamera = townCamera;
            this.tapMask = tapMask;
            this.screens = screens;
            this.scenes = scenes;
            this.route = route;
            this.bests = bests;
            this.challengeBest = challengeBest;
            this.text = text;
            this.config = config;
            lastLevelNumber = spots.Where(s => s != null && !s.IsChallenge).Select(s => s.LevelNumber).DefaultIfEmpty(1).Max();
            // play order for the path: Level 1, 2, 3, then the recycling corner
            playOrder = spots.Where(s => s != null).OrderBy(s => s.IsChallenge ? int.MaxValue : s.LevelNumber).ToList();

            player.Configure(config.WalkSpeed);
            player.Arrived += OnArrived;
            player.WalkStarted += OnWalkStarted;
            hud.BackClicked += OnBack;
            hud.EnterClicked += OnEnter;
            hud.CloseClicked += OnClose;
            text.LanguageChanged += Refresh;
            if (this.amy != null)
            {
                amy.Chip.Clicked += WalkToAmy;
                talk.Ended += OnTalkEnded;
            }
            // D91: a tap on a spot's name chip walks the player to the spot, as a tap on its litter does
            foreach (var spot in spots)
            {
                if (spot == null || spot.Chip == null) continue;
                var chosen = spot;
                Action handler = () => OnChipClicked(chosen);
                spot.Chip.Clicked += handler;
                chipHandlers.Add((spot.Chip, handler));
            }
        }

        /// Shows every spot's state, the star total and the hint; places the player (at the spot they come back to, or
        /// at the start) and plays the clean-up of a spot that has just turned clean.
        public void Open(Vector3 start)
        {
            hud.HideCard();
            Refresh();
            var back = route != null ? route.TakeCelebration() : 0;
            var spot = back > 0 ? spots.FirstOrDefault(s => s != null && s.LevelNumber == back) : null;
            if (spot != null)
            {
                player.Place(spot.StandPoint, spot.Position);
                if (StateOf(spot).Cleaned) spot.Celebrate();
            }
            else player.Place(start);
        }

        void Refresh()
        {
            var total = 0;
            var challengeScore = challengeBest?.Best ?? 0;
            foreach (var spot in spots)
            {
                if (spot == null) continue;
                var state = StateOf(spot);
                total += state.Stars;
                spot.Show(state);
                if (spot.Chip != null)
                    spot.Chip.Show(text.Get(spot.NameKey), TownRules.ChipFor(state, spot.IsChallenge, challengeScore));
            }
            hud.ShowStars(text.Format(TextKeys.TownStars, total, lastLevelNumber * 3));
            // D129: Amy waits in the town once Level 3 is finished
            var amyHere = amy != null && TownRules.AmyIsHere(lastLevelNumber, Finished, journeyFinished, config.PreviewAllDirty);
            if (amy != null)
            {
                amy.SetShown(amyHere);
                amy.Chip.Show(text.Get(TextKeys.TalkAmy), new SpotChip(amyHere ? SpotChipStatus.Open : SpotChipStatus.Locked, 0));
            }
            hud.ShowHint(text.Get(amyHere && !talkedToAmy ? TextKeys.TownHintAmy : TextKeys.TownHint));
            if (cardSpot != null && hud.CardOpen) ShowCard(cardSpot);
            else UpdateGuide();
        }

        // The dotted path from the player to the next spot to clean (none while a card is open or all spots are clean).
        void UpdateGuide()
        {
            if (path == null) return;
            if (hud.CardOpen)
            {
                path.Hide();
                return;
            }
            var next = NextSpot();
            if (next == null) path.Hide();
            else path.Guide(player.transform, next.StandPoint);
        }

        // The next spot to clean: the first open, dirty one in play order (TownRules.NextSpot), or null.
        TownSpotView NextSpot()
        {
            playStates.Clear();
            foreach (var spot in playOrder) playStates.Add(StateOf(spot));
            var next = TownRules.NextSpot(playStates);
            return next < 0 ? null : playOrder[next];
        }

        bool Finished(int level) => bests != null && bests.All.ContainsKey(level);

        SpotState StateOf(TownSpotView spot)
        {
            int Stars(int n) => bests != null && bests.All.TryGetValue(n, out var best) ? best.Stars : 0;
            var state = spot.IsChallenge
                ? TownRules.ForChallenge(lastLevelNumber, Finished, challengeBest?.Best ?? 0)
                : TownRules.ForLevel(spot.LevelNumber, Finished, Stars, config.CleanStars);
            // TownConfig → Preview All Dirty (testing): every spot open with its litter, whatever the save says
            return config.PreviewAllDirty ? new SpotState(true, state.Finished, false, state.Stars) : state;
        }

        /// Every frame while the town is shown and its buttons work.
        public void Tick()
        {
            if (townCamera == null) return;
            if (talk != null && talk.Running)
            {
                talk.Tick();
                return;
            }
            UpdateHover();
            Rest(Time.deltaTime);
            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;
            var screen = pointer.position.ReadValue();
            if (OverInterface(screen)) return;

            var ray = townCamera.ScreenPointToRay(screen);
            if (!Physics.Raycast(ray, out var hit, 500f, tapMask, QueryTriggerInteraction.Collide)) return;

            CloseCardForWalk();
            toSeat = toAmy = false;
            var spot = SpotOf(hit.collider);
            if (spot != null) WalkToSpot(spot);
            else if (IsSeat(hit.collider)) WalkToSeat();
            else if (IsAmy(hit.collider)) WalkToAmy();
            else
            {
                target = null;
                player.WalkTo(hit.point);
            }
        }

        // D91: a spot's name chip was tapped (its Button; the town screen's CanvasGroup must be interactable).
        void OnChipClicked(TownSpotView spot)
        {
            if (spot == null) return;
            toSeat = toAmy = false;
            CloseCardForWalk();
            WalkToSpot(spot);
        }

        void CloseCardForWalk()
        {
            var wasOpen = hud.CardOpen;
            hud.HideCard();
            cardSpot = null;
            if (wasOpen) UpdateGuide();
        }

        // Walks the player to the spot's stand point; its card opens on arrival (at once if they already stand there).
        void WalkToSpot(TownSpotView spot)
        {
            target = spot;
            if (Vector3.Distance(Flat(player.Position), Flat(spot.StandPoint)) <= config.ArriveDistance) OnArrived();
            else if (!player.WalkTo(spot.StandPoint)) target = null;
        }

        bool IsAmy(Collider area) => amy != null && amy.Owns(area);

        // D129: a tap on Amy or her chip: the player walks up to her and the talk starts.
        void WalkToAmy()
        {
            CloseCardForWalk();
            target = null;
            toSeat = false;
            toAmy = true;
            if (Vector3.Distance(Flat(player.Position), Flat(amy.StandPoint)) <= config.ArriveDistance) OnArrived();
            else toAmy = player.WalkTo(amy.StandPoint);
        }

        void BeginTalk()
        {
            player.Stop();
            path?.Hide();
            if (ripples != null) ripples.HideAll();
            cursor?.SetWorldHover(null);
            hud.SetTalking(true);
            talk.Begin();
        }

        void OnTalkEnded(bool finished)
        {
            talkedToAmy |= finished;
            hud.SetTalking(false);
            Refresh();
        }

        bool IsSeat(Collider area) => seat != null && seat.Owns(area);

        // More than 5 seconds on the bench earns an achievement, once each time they sit down.
        void Rest(float deltaSeconds)
        {
            if (!player.Seated)
            {
                seatedFor = 0f;
                return;
            }
            var before = seatedFor;
            seatedFor += deltaSeconds;
            if (before <= RestSeconds && seatedFor > RestSeconds) EventBus<BenchRested>.Publish(new BenchRested());
        }

        // D126: a tap on the bench: the player walks up to it and sits down until the next tap elsewhere; another tap
        // on the bench changes how they sit.
        void WalkToSeat()
        {
            target = null;
            if (player.Seated) player.ChangeSitPose();
            else if (!player.IsAt(seat.transform)) toSeat = player.WalkTo(seat.transform.position);
        }

        static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

        // The spot a tap area belongs to (its pile), or null for the street.
        TownSpotView SpotOf(Collider area)
        {
            foreach (var spot in spots)
                if (spot != null && spot.Owns(area)) return spot;
            return null;
        }

        // D85: with a mouse, the green arrow over a spot or the bench (what a click there would walk to), the ink arrow over the
        // street. The interface under the pointer wins in CursorService, so this only casts into the town. A touch has
        // no hover, and on Android the service is not active, so nothing is cast there.
        void UpdateHover()
        {
            if (cursor == null || !cursor.Active) return;
            var mouse = Mouse.current;
            var overSpot = mouse != null &&
                Physics.Raycast(townCamera.ScreenPointToRay(mouse.position.ReadValue()), out var hit, 500f, tapMask,
                    QueryTriggerInteraction.Collide) &&
                (SpotOf(hit.collider) != null || IsSeat(hit.collider) || IsAmy(hit.collider));
            cursor.SetWorldHover(overSpot ? CursorKind.Hover : (CursorKind?)null);
        }

        // A tap on a button or card goes to the interface, not the street.
        bool OverInterface(Vector2 screen)
        {
            var events = EventSystem.current;
            if (events == null) return false;
            uiHits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = screen }, uiHits);
            return uiHits.Count > 0;
        }

        // D84: a tap has sent the player walking (to a street point or a spot's stand point): the click ripple where
        // they are going (none with Reduce animations, TapRipplePool) and the tap sound (the Audio feature).
        void OnWalkStarted(Vector3 destination)
        {
            if (ripples != null) ripples.Play(destination);
            EventBus<TownWalkStarted>.Publish(new TownWalkStarted(destination));
        }

        void OnArrived()
        {
            if (toSeat)
            {
                toSeat = false;
                player.SitOn(seat.transform);
                return;
            }
            if (toAmy)
            {
                toAmy = false;
                BeginTalk();
                return;
            }
            if (target == null) return;
            var spot = target;
            target = null;
            ShowCard(spot);
        }

        void ShowCard(TownSpotView spot)
        {
            cardSpot = spot;
            var state = StateOf(spot);
            var title = text.Get(spot.NameKey);
            string body;
            string subtitle = null;
            var stars = -1;
            if (!state.Unlocked)
            {
                var before = spots.FirstOrDefault(s => s != null && !s.IsChallenge &&
                                                       s.LevelNumber == (spot.IsChallenge ? lastLevelNumber : spot.LevelNumber - 1));
                body = text.Format(TextKeys.TownLocked, before != null ? text.Get(before.NameKey) : string.Empty);
            }
            else if (spot.IsChallenge) body = text.Get(TextKeys.TownChallengeBody);
            else
            {
                subtitle = text.Format(TextKeys.HudLevel, spot.LevelNumber);
                stars = state.Stars;
                body = stars >= 3 ? text.Get(TextKeys.TownMaxStars)
                    : state.Cleaned ? text.Get(TextKeys.TownClean)
                    : text.Format(TextKeys.TownDirty, Math.Max(1, config.CleanStars));
            }
            var enterKey = !spot.IsChallenge && stars >= 3 ? TextKeys.TownReplay : TextKeys.TownEnter;
            hud.ShowCard(title, body, text.Get(enterKey), state.Unlocked, stars, subtitle);
            path?.Hide();
        }

        void OnEnter()
        {
            if (cardSpot == null || !StateOf(cardSpot).Unlocked) return;
            // D95: behind the loading card, which waits for a tap before the level's 3-2-1 (the beta's F3)
            if (cardSpot.IsChallenge)
            {
                route?.EnterChallenge();
                scenes.Load(SceneNames.Challenge, LoadingCards.Challenge(text));
            }
            else
            {
                route?.EnterLevel(cardSpot.LevelNumber - 1);
                scenes.Load(SceneNames.Gameplay, LoadingCards.Place(text, cardSpot.NameKey));
            }
        }

        void OnClose()
        {
            hud.HideCard();
            cardSpot = null;
            UpdateGuide();
        }

        void OnBack()
        {
            player.Stop();
            path?.Hide();
            route?.Clear();
            screens.Show(MenuScreen.MainMenu);
        }

        public void Dispose()
        {
            player.Arrived -= OnArrived;
            player.WalkStarted -= OnWalkStarted;
            hud.BackClicked -= OnBack;
            hud.EnterClicked -= OnEnter;
            hud.CloseClicked -= OnClose;
            text.LanguageChanged -= Refresh;
            if (amy != null)
            {
                amy.Chip.Clicked -= WalkToAmy;
                talk.Ended -= OnTalkEnded;
                talk.Dispose();
                hud.SetTalking(false);
            }
            foreach (var (chip, handler) in chipHandlers)
                if (chip != null) chip.Clicked -= handler;
            chipHandlers.Clear();
            cursor?.SetWorldHover(null);
        }
    }
}
