using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Cursors;
using Recreo.Data;
using Recreo.Town;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Recreo.Tutorial
{
    /// The tutorial's first two lessons, on the sky island (D86, 3 Dec 2026), before the practice room (D81).
    ///
    /// Lesson 1 (Walk): tap the ground and the player walks there, as in the walkable town (the same player view,
    /// click ripple and tap sound); the pointer taps a spot on the grass; two walks finish it. Lesson 2 (SpotCard):
    /// tap the tower (or follow the green path to its door); the player walks there and the door's card opens, like a
    /// town spot's card; its Go inside button swings the door open and loads the practice room, whose step count goes on from these
    /// two lessons ("3 / 16"). Skip (held, D90; hidden on the first Journey until lesson 1 is done) leaves: back to How
    /// to Play when the island was opened from there, otherwise into the walkable town (the tutorial then counts as
    /// seen, as a Skip in the practice room does).
    ///
    /// Plain C#: SkyIslandInstaller builds it when the island screen opens and disposes it when it closes. The lesson
    /// rules are TutorialLessonSequence's, the same as the practice room's.
    public class SkyIslandController : IDisposable
    {
        readonly SkyIslandView island;
        readonly TownPlayerView player;
        readonly TownHudView card;
        readonly TutorialOverlayView overlay;
        readonly RectTransform anchor;
        readonly Camera camera;
        readonly LayerMask tapMask;
        readonly TutorialConfig config;
        readonly JourneyRoute route;
        readonly ISceneLoader scenes;
        readonly IMenuScreens screens;
        readonly bool hasTown;
        readonly ILocalizationService text;
        readonly ITutorialProgressStore store;
        readonly TownPathView path;
        readonly TapRipplePool ripples;
        readonly ICursorService cursor;
        readonly TutorialLessonSequence sequence;
        readonly List<RaycastResult> uiHits = new();
        readonly int totalSteps;

        bool toDoor;
        bool leaving;
        bool skipShown; // D90: once Skip has appeared it stays
        float nextLessonIn = -1f;
        float enterIn = -1f;
        Transform pointed;

        public SkyIslandController(SkyIslandView island, TownPlayerView player, TownHudView card,
            TutorialOverlayView overlay, RectTransform anchor, Camera camera, LayerMask tapMask, TutorialConfig config,
            JourneyRoute route, ISceneLoader scenes, IMenuScreens screens, bool hasTown, ILocalizationService text,
            ITutorialProgressStore store = null, TownPathView path = null, TapRipplePool ripples = null,
            ICursorService cursor = null)
        {
            this.island = island;
            this.player = player;
            this.card = card;
            this.overlay = overlay;
            this.anchor = anchor;
            this.camera = camera;
            this.tapMask = tapMask;
            this.config = config;
            this.route = route;
            this.scenes = scenes;
            this.screens = screens;
            this.hasTown = hasTown;
            this.text = text;
            this.store = store;
            this.path = path;
            this.ripples = ripples;
            this.cursor = cursor;

            var steps = new List<TutorialStep>();
            foreach (var lesson in config.SkyIslandLessons) steps.Add(TutorialStep.From(lesson));
            sequence = new TutorialLessonSequence(steps);
            totalSteps = config.SkyIslandLessons.Count + config.Lessons.Count;

            player.Configure(config.IslandWalkSpeed);
            player.WalkStarted += OnWalkStarted;
            player.Arrived += OnArrived;
            card.EnterClicked += OnEnter;
            card.CloseClicked += OnClose;
            overlay.NextClicked += OnNext;
            overlay.SkipHeld += OnSkip;
            overlay.SetSkipHoldSeconds(config.SkipHoldSeconds);
            text.LanguageChanged += ShowLesson;
        }

        bool FromHowToPlay => route != null && route.SkyIslandFromHowToPlay;

        TutorialLesson Lesson => sequence.IsFinished ? null : config.SkyIslandLessons[sequence.Index];

        bool DoorLesson => Lesson != null && Lesson.Goal == TutorialGoal.Door;

        /// The island opens: the player at the start, facing the spot to tap; the first lesson.
        public void Open()
        {
            overlay.SetVisible(true);
            overlay.ShowDoor(null);
            card.HideCard();
            card.ShowHint(string.Empty);
            path?.Hide();
            var start = island.StartPoint != null ? island.StartPoint.position : player.Position;
            player.Place(start, island.TapHere != null ? island.TapHere.position : (Vector3?)null);
            sequence.Restart();
            ShowLesson();
        }

        void ShowLesson()
        {
            var lesson = Lesson;
            if (lesson == null) return;
            overlay.ShowLesson(text.Get(lesson.TitleKey), text.Get(lesson.BodyKey),
                text.Format(TextKeys.TutorialStep, sequence.Index + 1, totalSteps), lesson.Goal == TutorialGoal.Continue);
            // D90: hold-to-skip (top left) appears once the first lesson is done, or at once from How to Play.
            skipShown |= TutorialSkipRule.Visible(FromHowToPlay, sequence.Index);
            overlay.SetSkipVisible(skipShown);
            if (card.CardOpen) ShowCard();
            Guide();
            Point();
        }

        /// Every frame while the island's buttons work.
        public void Tick(float deltaSeconds)
        {
            if (enterIn >= 0f)
            {
                enterIn -= deltaSeconds;
                if (enterIn < 0f) GoInside();
                return;
            }
            if (leaving) return;
            if (nextLessonIn >= 0f)
            {
                nextLessonIn -= deltaSeconds;
                if (nextLessonIn < 0f)
                {
                    sequence.Advance();
                    ShowLesson();
                }
            }
            MoveAnchor();
            UpdateHover();

            var pointer = Pointer.current;
            if (camera == null || pointer == null || !pointer.press.wasPressedThisFrame) return;
            var screen = pointer.position.ReadValue();
            if (OverInterface(screen)) return;
            if (!Physics.Raycast(camera.ScreenPointToRay(screen), out var hit, 500f, tapMask, QueryTriggerInteraction.Collide)) return;

            if (card.CardOpen)
            {
                card.HideCard();
                Guide();
                Point();
            }
            toDoor = false;
            if (IsDoor(hit.collider) && DoorLesson && island.DoorStand != null)
            {
                toDoor = true;
                var stand = island.DoorStand.position;
                if (Vector3.Distance(Flat(player.Position), Flat(stand)) <= config.IslandArriveDistance) OnArrived();
                else if (!player.WalkTo(stand)) toDoor = false;
            }
            else player.WalkTo(IsDoor(hit.collider) && island.DoorStand != null ? island.DoorStand.position : hit.point);
        }

        static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

        bool IsDoor(Collider c) => c != null && c == island.DoorTap;

        // A tap on a button, the bubble or the card goes to the interface, not the island.
        bool OverInterface(Vector2 screen)
        {
            var events = EventSystem.current;
            if (events == null) return false;
            uiHits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = screen }, uiHits);
            return uiHits.Count > 0;
        }

        // D85's cursors: the green arrow over the door in the door lesson (a mouse only).
        void UpdateHover()
        {
            if (cursor == null || !cursor.Active || camera == null) return;
            var mouse = Mouse.current;
            var overDoor = DoorLesson && mouse != null &&
                           Physics.Raycast(camera.ScreenPointToRay(mouse.position.ReadValue()), out var hit, 500f, tapMask,
                               QueryTriggerInteraction.Collide) && IsDoor(hit.collider);
            cursor.SetWorldHover(overDoor ? CursorKind.Hover : (CursorKind?)null);
        }

        // As in the town (D84): the ripple where the player is going and the tap sound; and the walking lesson counts it.
        void OnWalkStarted(Vector3 destination)
        {
            if (ripples != null) ripples.Play(destination);
            EventBus<TownWalkStarted>.Publish(new TownWalkStarted(destination));
            Report(TutorialGoal.Walked);
        }

        void OnArrived()
        {
            if (!toDoor) return;
            toDoor = false;
            ShowCard();
        }

        void ShowCard()
        {
            card.ShowCard(text.Get(TextKeys.IslandCardTitle), text.Get(TextKeys.IslandCardBody), text.Get(TextKeys.IslandCardEnter), true);
            path?.Hide();
            overlay.HidePointer();
            pointed = null;
        }

        void OnClose()
        {
            card.HideCard();
            Guide();
            Point();
        }

        void OnNext() => Report(TutorialGoal.Continue);

        // Enter on the door's card: the door swings open, then the practice room loads.
        void OnEnter()
        {
            if (leaving || !DoorLesson) return;
            sequence.Report(TutorialGoal.Door);
            leaving = true;
            card.HideCard();
            overlay.HidePointer();
            path?.Hide();
            player.Stop();
            island.OpenDoor(config.IslandDoorSeconds);
            EventBus<TutorialDoorOpened>.Publish(new TutorialDoorOpened());
            enterIn = UiTween.Reduced ? 0f : config.IslandDoorSeconds;
        }

        void GoInside()
        {
            enterIn = -1f;
            if (route != null) route.EnterTutorial(FromHowToPlay, config.SkyIslandLessons.Count);
            scenes.Load(SceneNames.Gameplay, LoadingCards.Practice(text)); // D95: the loading card before the room
        }

        void OnSkip()
        {
            if (leaving) return;
            leaving = true;
            player.Stop();
            overlay.HidePointer();
            path?.Hide();
            if (FromHowToPlay)
            {
                route.Clear();
                scenes.FadeThrough(() => screens.ShowNow(MenuScreen.HowToPlay));
                return;
            }
            // From the first Journey: the tutorial counts as seen (as Skip in the practice room) and the town opens.
            store?.Mark(false);
            route?.Clear();
            // D95: into the town behind the loading card, as from the practice room's Skip
            if (hasTown) scenes.FadeThrough(() => screens.ShowNow(MenuScreen.Town), LoadingCards.Town(text));
            else scenes.FadeThrough(() => screens.ShowNow(MenuScreen.MainMenu));
        }

        void Report(TutorialGoal what)
        {
            if (leaving || nextLessonIn >= 0f) return;
            if (!sequence.Report(what)) return;
            if (!sequence.GoalMet) return;
            overlay.HidePointer();
            pointed = null;
            // The door lesson ends at the door (Enter), not by itself.
            if (sequence.CanAdvance(0) && sequence.Current.Goal != TutorialGoal.Door) nextLessonIn = config.NextLessonDelaySeconds;
        }

        // The green path to the door during the door lesson (none while the card is open).
        void Guide()
        {
            if (path == null) return;
            if (DoorLesson && !card.CardOpen && !leaving && island.DoorStand != null) path.Guide(player.transform, island.DoorStand.position);
            else path.Hide();
        }

        // The pointer taps a spot on the grass (the walking lesson) or the tower's door (the door lesson). It follows an
        // anchor on the overlay that is moved every frame to where that point is on the screen.
        void Point()
        {
            var lesson = Lesson;
            pointed = null;
            if (lesson == null || sequence.GoalMet || card.CardOpen || anchor == null)
            {
                overlay.HidePointer();
                return;
            }
            pointed = lesson.Pointer switch
            {
                TutorialPointer.Floor => island.TapHere,
                TutorialPointer.Door => island.DoorTarget,
                _ => null
            };
            if (pointed == null)
            {
                overlay.HidePointer();
                return;
            }
            MoveAnchor();
            overlay.PointAt(anchor, Vector2.zero);
        }

        void MoveAnchor()
        {
            if (pointed == null || anchor == null) return;
            var parent = anchor.parent as RectTransform;
            if (parent == null) return;
            var canvas = parent.GetComponentInParent<Canvas>();
            var uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.rootCanvas.worldCamera : null;
            if (!SkyIslandView.TryScreenPoint(camera, pointed.position, out var screen) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, uiCamera, out var local))
            {
                anchor.localPosition = new Vector3(100000f, 100000f, 0f); // behind the camera: off the screen
                return;
            }
            anchor.localPosition = new Vector3(local.x, local.y, 0f);
        }

        public void Dispose()
        {
            player.WalkStarted -= OnWalkStarted;
            player.Arrived -= OnArrived;
            card.EnterClicked -= OnEnter;
            card.CloseClicked -= OnClose;
            overlay.NextClicked -= OnNext;
            overlay.SkipHeld -= OnSkip;
            text.LanguageChanged -= ShowLesson;
            cursor?.SetWorldHover(null);
        }
    }
}
