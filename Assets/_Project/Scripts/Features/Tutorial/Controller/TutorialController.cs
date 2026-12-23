using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Town;
using UnityEngine;

namespace Recreo.Tutorial
{
    /// The tutorial level (D81), in the Gameplay scene instead of LevelFlowController and SortingController. It plays
    /// TutorialConfig's lessons one after another in the practice room: each lesson's bins arrive (BinRowMotion), its
    /// bubble and pointing hand appear (TutorialOverlayView), its items appear on the real play field (ItemField,
    /// ItemFieldPresenter, the real drag, bins, Freeze, skill check and full bins), and the lesson waits for its goal
    /// (TutorialLessonSequence). A lesson whose items are gone before the goal starts again, a few times at most. The
    /// last lesson opens the room's door (PracticeRoomView); walking through it finishes the tutorial: the
    /// "tutorial_done" achievement, then the walkable town. Skip (or End Game) leaves without the achievement.
    ///
    /// The score is shown but never saved, and its sorts don't unlock achievements or Recycling Guide cards (their
    /// events carry Practice). There is no clock and no results screen.
    public class TutorialController : IDisposable
    {
        // How long an item lies there before the cat lesson's cat comes for it (D116).
        const float CatWaitSeconds = 1.5f;
        // An item with no countdown: its lifetime is long enough never to run out.
        const float NoCountdownSeconds = 100000f;

        readonly TutorialConfig config;
        readonly TutorialScoring scoring;
        readonly HudView hud;
        readonly SceneryView scenery;
        readonly CountdownView countdown;
        readonly IReadOnlyList<BinView> bins;
        readonly BinRowMotion binRow;
        readonly ItemFieldPresenter presenter;
        readonly ItemLayerView itemLayer;
        readonly FreezeController freeze;
        readonly SkillCheckController skill;
        readonly BinFillController binFill;
        readonly CatController cat;
        readonly BagController bag;
        readonly PasserByController passer;
        readonly SkillTokenView token;
        readonly TutorialOverlayView view;
        readonly PracticeRoomView room;
        readonly ILocalizationService text;
        readonly ISceneLoader scenes;
        readonly JourneyRoute route;
        readonly ITutorialProgressStore store;

        readonly TutorialLessonSequence sequence;
        readonly Queue<WasteItemData> pending = new();
        readonly List<FieldItem> lessonItems = new();
        IReadOnlyList<WasteItemData> lastItems;
        ItemField field;
        bool pendingMystery;
        bool running;
        bool leaving;
        bool skipShown; // D90: once Skip has appeared it stays (also after pause → Restart)
        bool slowMotion;
        float nextLessonIn = -1f;
        float catIn;
        readonly int stepsBefore; // D86: the sky island's lessons, already played ("3 / 16" goes on from them)

        public TutorialController(TutorialConfig config, ScoringConfig scoringConfig, ScoreModel score, HudView hud,
            SceneryView scenery, CountdownView countdown, IReadOnlyList<BinView> bins, BinRowMotion binRow,
            CategoryCatalog catalog, ItemFieldPresenter presenter, ItemLayerView itemLayer, FreezeController freeze,
            SkillCheckController skill, BinFillController binFill, CatController cat, BagController bag, PasserByController passer, SkillTokenView token, TutorialOverlayView view,
            PracticeRoomView room, ILocalizationService text, ISceneLoader scenes, JourneyRoute route,
            ITutorialProgressStore store)
        {
            this.config = config;
            this.hud = hud;
            this.scenery = scenery;
            this.countdown = countdown;
            this.bins = bins;
            this.binRow = binRow;
            this.presenter = presenter;
            this.itemLayer = itemLayer;
            this.freeze = freeze;
            this.skill = skill;
            this.binFill = binFill;
            this.cat = cat;
            this.bag = bag;
            this.passer = passer;
            this.token = token;
            this.view = view;
            this.room = room;
            this.text = text;
            this.scenes = scenes;
            this.route = route;
            this.store = store;
            scoring = new TutorialScoring(scoringConfig, score);
            stepsBefore = route != null ? route.TutorialStepsBefore : 0;

            var steps = new List<TutorialStep>();
            foreach (var lesson in config.Lessons) steps.Add(TutorialStep.From(lesson));
            sequence = new TutorialLessonSequence(steps);

            Bins.Setup(bins, catalog, text);

            presenter.Dropped += OnDropped;
            presenter.Missed += OnMissed;
            skill.Completed += OnSkillCompleted;
            view.NextClicked += OnNextClicked;
            view.SkipHeld += OnSkipHeld;
            view.SetSkipHoldSeconds(config.SkipHoldSeconds);
            view.DoorClicked += OnDoorClicked;
            EventBus<FreezeUsed>.Subscribe(OnFreezeUsed);
            EventBus<BinEmptied>.Subscribe(OnBinEmptied);
            EventBus<BinContaminated>.Subscribe(OnBinContaminated);
            binFill.Cleaned += OnBinCleaned;
            cat.Escaped += OnCatEscaped;
            cat.Stopped += OnCatStopped;
            cat.Left += Point;
            bag.Opened += OnBagOpened;
        }

        TutorialLesson Lesson => sequence.IsFinished ? null : config.Lessons[sequence.Index];

        /// Opens the practice room and starts the first lesson.
        public void Begin()
        {
            view.SetVisible(true);
            itemLayer.KeepClearToo(view.Bubble);
            countdown.Stop();
            hud.ShowLevel(text.Get(config.HudLabelKey));
            hud.ShowSetting(text.Get(config.SettingKey));
            hud.SetTimerVisible(false);
            scenery.ShowPractice();
            StartRun();
        }

        /// Every frame (game time): the items, Freeze and the token; then the pause before the next lesson.
        public void Tick(float deltaSeconds)
        {
            if (!running) return;

            freeze.Tick(deltaSeconds);
            skill.Tick(deltaSeconds);
            field?.Tick(deltaSeconds);
            cat.Tick(deltaSeconds);
            passer.Tick(deltaSeconds);
            presenter.Tick(deltaSeconds);

            // The token lesson: a token that ran out comes back until it is tapped.
            var lesson = Lesson;
            if (lesson != null && lesson.OfferToken && !sequence.GoalMet && !skill.TokenShown && !skill.IsOpen)
            {
                if (skill.Offer(config.TokenSeconds)) Point();
            }

            // The cat lesson (D116): he comes again until he is tapped.
            if (lesson != null && lesson.Goal == TutorialGoal.CatStopped && !sequence.GoalMet && !cat.Busy && lessonItems.Count > 0)
            {
                catIn -= deltaSeconds;
                if (catIn <= 0f && cat.TryStart(field))
                {
                    catIn = CatWaitSeconds;
                    Point();
                }
            }

            if (nextLessonIn < 0f) return;
            nextLessonIn -= deltaSeconds;
            if (nextLessonIn > 0f) return;
            nextLessonIn = -1f;
            sequence.Advance();
            StartLesson();
        }

        /// Pause menu → Restart: the tutorial from its first lesson.
        public void Restart()
        {
            if (leaving) return;
            StopField();
            presenter.ClearAll();
            StartRun();
        }

        /// Pause menu → End Game: leaves like Skip.
        public void End() => Leave(false);

        void StartRun()
        {
            running = true;
            SetSlowMotion(false);
            scoring.Reset();
            sequence.Restart();
            pending.Clear();
            lessonItems.Clear();
            lastItems = null;
            pendingMystery = false;
            nextLessonIn = -1f;

            cat.Reset();
            passer.Reset();
            bag.Reset();
            catIn = CatWaitSeconds;
            StopField();
            field = new ItemField(TakeNext, 1, NoCountdownSeconds, config.SpawnDelaySeconds) { WaitsForMore = true };
            presenter.ClearGuide();
            presenter.Bind(field);
            // Subscribed after the presenter, so the item's card already exists when it may become a mystery item.
            field.Spawned += OnSpawned;

            freeze.Reset(null);    // the Freeze button stays hidden until its lesson
            skill.Reset();
            skill.ShowMultiplier(null);
            binFill.Begin(0);      // bins never fill by themselves here; the full-bin lesson fills one
            binRow.ShowOnly(bins, Array.Empty<BinView>());
            room?.CloseDoor();
            view.ShowDoor(null);
            view.HidePointer();
            StartLesson();
        }

        bool InRush => Lesson != null && Lesson.Mechanic == TutorialMechanic.FinalRush; // D119

        // D90: Skip (hold to skip, top left) appears once the tutorial's first lesson is done, counting the sky island's
        // lessons, or at once when the tutorial was replayed from How to Play.
        void ShowSkip()
        {
            skipShown |= TutorialSkipRule.Visible(route != null && route.TutorialFromHowToPlay, stepsBefore + sequence.Index);
            view.SetSkipVisible(skipShown);
        }

        void StopField()
        {
            if (field == null) return;
            field.Stop();
            field.Spawned -= OnSpawned;
            presenter.Unbind();
            field = null;
        }

        WasteItemData TakeNext() => pending.Count > 0 ? pending.Dequeue() : null;

        void StartLesson()
        {
            var lesson = Lesson;
            if (lesson == null) return;
            EventBus<TutorialLessonStarted>.Publish(new TutorialLessonStarted(sequence.Index));

            // Bins that arrive now pop up; the others slide aside.
            var arriving = new List<BinView>();
            foreach (var bin in bins)
                if (!bin.gameObject.activeSelf && Contains(lesson.AddBins, bin.Category)) arriving.Add(bin);
            if (arriving.Count > 0) binRow.Arrive(bins, arriving, config.BinArriveSeconds);

            view.ShowLesson(text.Get(lesson.TitleKey), text.Get(lesson.BodyKey),
                text.Format(TextKeys.TutorialStep, stepsBefore + sequence.Index + 1, stepsBefore + sequence.Count),
                lesson.Goal == TutorialGoal.Continue);
            ShowSkip();
            if (InRush) EventBus<FinalRushStarted>.Publish(new FinalRushStarted());

            if (lesson.ChargeFreeze)
            {
                freeze.Reset(field);
                freeze.Grant();
            }
            if (lesson.FillsBin) binFill.FillUp(lesson.FillBin, config.FullBinCapacity);
            // D89: the dirty-bin lessons: the bin one wrong sort from contaminated, or contaminated.
            if (lesson.SoilSteps > 0) binFill.Soil(lesson.SoilBin, lesson.SoilSteps, config.ContaminateAfter);
            if (lesson.OfferToken) skill.Offer(config.TokenSeconds);
            if (lesson.OpensDoor) OpenDoor();

            // A lesson with its own items shows them; one without carries on with the items already out (e.g. sort the
            // bottle the guide has just explained), or brings back the last ones if none is left.
            if (lesson.Items.Count > 0) SpawnItems(lesson, lesson.Items);
            else if (lessonItems.Count == 0 && NeedsItems(lesson.Goal) && lastItems != null) SpawnItems(lesson, lastItems);
            Point();
        }

        void SpawnItems(TutorialLesson lesson, IReadOnlyList<WasteItemData> items)
        {
            lessonItems.Clear();
            lastItems = items;
            pendingMystery = lesson.Mystery;
            field.LifetimeSeconds = lesson.ItemSeconds > 0f ? lesson.ItemSeconds : NoCountdownSeconds;
            foreach (var item in items) if (item != null) pending.Enqueue(item);
            field.MaxOnScreen = Math.Max(1, field.Active.Count + pending.Count);
            if (lesson.Goal == TutorialGoal.BagOpened) bag.TryStart(field, items.Count); // they come in the bag (D117)
            if (lesson.Mechanic == TutorialMechanic.PasserBy) passer.TryStart(field, items.Count); // thrown (D120)
        }

        static bool NeedsItems(TutorialGoal goal) => goal is TutorialGoal.SortCorrect or TutorialGoal.WrongDrop
            or TutorialGoal.Missed or TutorialGoal.Rescued or TutorialGoal.FreezeUsed or TutorialGoal.BinEmptied
            or TutorialGoal.BinContaminated or TutorialGoal.BinCleaned or TutorialGoal.CatStopped;

        void OnSpawned(FieldItem item)
        {
            lessonItems.Add(item);
            if (pendingMystery)
            {
                pendingMystery = false;
                item.IsMystery = true;
                presenter.MarkMystery(item);
                EventBus<MysteryItemAppeared>.Publish(new MysteryItemAppeared());
            }
            Point();
        }

        // The hand: at the lesson's target, or hidden when it isn't there (yet).
        void Point()
        {
            var lesson = Lesson;
            if (lesson == null || sequence.GoalMet)
            {
                view.HidePointer();
                return;
            }
            switch (lesson.Pointer)
            {
                case TutorialPointer.Item:
                    PointOrHide(NewestItemView(), new Vector2(46f, -46f));
                    break;
                case TutorialPointer.DragItemToBin:
                    var from = NewestItemView();
                    var to = BinFor(lesson.PointBin);
                    if (from != null && to != null) view.PointDrag(from, to.DropPoint);
                    else view.HidePointer();
                    break;
                case TutorialPointer.Bin:
                    var bin = BinFor(lesson.PointBin);
                    PointOrHide(bin != null ? bin.DropPoint : null, new Vector2(70f, 40f));
                    break;
                case TutorialPointer.Score:
                    PointOrHide(hud.ScoreAnchor, new Vector2(60f, -50f));
                    break;
                case TutorialPointer.FreezeButton:
                    PointOrHide(hud.FreezeAnchor, new Vector2(40f, -50f));
                    break;
                case TutorialPointer.Token:
                    PointOrHide(skill.TokenShown && token != null ? (RectTransform)token.transform : null, new Vector2(40f, -40f));
                    break;
                case TutorialPointer.Cat:
                    PointOrHide(cat.Target, new Vector2(30f, -40f));
                    break;
                case TutorialPointer.Bag:
                    PointOrHide(bag.Target, new Vector2(40f, -40f));
                    break;
                case TutorialPointer.Door:
                    PointOrHide(view.DoorButtonRect, new Vector2(0f, -30f));
                    break;
                default:
                    view.HidePointer();
                    break;
            }
        }

        void PointOrHide(RectTransform target, Vector2 offset)
        {
            if (target != null) view.PointAt(target, offset);
            else view.HidePointer();
        }

        RectTransform NewestItemView()
        {
            for (var i = lessonItems.Count - 1; i >= 0; i--)
            {
                var rect = presenter.ViewOf(lessonItems[i]);
                if (rect != null) return rect;
            }
            return null;
        }

        // ---------------------------------------------------------------- the player's actions

        void OnDropped(FieldItem item, BinView bin)
        {
            if (!running || leaving)
            {
                presenter.ReturnHome(item);
                return;
            }
            // A contaminated bin takes nothing until it is cleaned (D89); the drop isn't judged.
            if (binFill.IsContaminated(bin.Category))
            {
                presenter.Refuse(item, bin, text.Get(TextKeys.FeedbackBinContaminated));
                return;
            }
            // A full bin takes nothing until it is emptied (D64); the drop isn't judged.
            if (binFill.IsFull(bin.Category))
            {
                presenter.Refuse(item, bin, text.Get(TextKeys.FeedbackBinFull));
                return;
            }

            var result = scoring.Sort(item, bin.Category, InRush);
            EventBus<ItemSorted>.Publish(new ItemSorted(result.Correct, result.Attempt, result.ShowGuide,
                item.Data.IsTricky, item.Data.Id, practice: true));

            if (result.Correct)
            {
                field.Remove(item);
                binFill.Add(bin.Category, result.Points); // D89: the points join the bin's batch
                presenter.Accept(item, bin, GuideMessage.WithReason(Points(result), item.Data, text, item.Data.IsTricky),
                    InRush || result.MysteryBonus || result.Multiplier > 1f ? BinFeedback.Bonus : BinFeedback.Correct);
                freeze.Record(result.Attempt == 1 && !item.Rescued);
                skill.ShowMultiplier(scoring.Multiplier);
                lessonItems.Remove(item);
                Report(TutorialGoal.SortCorrect);
                CheckItemsGone();
                return;
            }

            freeze.Record(false);
            // The guide explains the right bin on the first mistake here (in a level, once only it is left).
            presenter.Reject(item, bin, text.Get(TextKeys.FeedbackIncorrect), GuideMessage.Build(item.Data, text));
            // D89: only a soiled bin (the dirty-bin lesson) gets dirtier here; the others have no limit.
            binFill.AddWrong(bin.Category);
            Report(TutorialGoal.WrongDrop);
        }

        // "+10", "+15 Mystery!", "+18 ×1.8", as in a level.
        string Points(SortResult result)
        {
            var points = $"+{result.Points}";
            if (result.MysteryBonus) points = text.Format(TextKeys.FeedbackMystery, points);
            return result.Multiplier > 1f
                ? text.Format(TextKeys.FeedbackMultiplied, points, SkillCheckController.Format(result.Multiplier))
                : points;
        }

        // An item ran out: it can be rescued while it flies to its bin (D54); the rescue lesson slows the game down.
        void OnMissed(FieldItem item)
        {
            if (!running || leaving) return;

            var binName = text.Get(TextKeys.CategoryName(item.Data.Category));
            if (item.Rescued)
            {
                presenter.ShowMissed(item, text.Format(TextKeys.GuideMissedNote, binName), text.Get(TextKeys.FeedbackMissed));
                Landed(item);
                return;
            }

            if (Lesson != null && Lesson.SlowMissedFlight) SetSlowMotion(true);
            presenter.ShowMissed(item, text.Format(TextKeys.GuideMissedNoteRescue, binName),
                text.Get(TextKeys.FeedbackMissed), () => OnRescued(item), () => Landed(item));
            Report(TutorialGoal.Missed);
        }

        void OnRescued(FieldItem item)
        {
            SetSlowMotion(false);
            if (!running || field == null || field.IsStopped) return;

            field.Return(item, presenter.RescueLifetimeSeconds);
            presenter.Rescue(item);
            EventBus<ItemRescued>.Publish(new ItemRescued());
            Report(TutorialGoal.Rescued);
            Point();
        }

        // A missed item landed in its bin: it's gone.
        void Landed(FieldItem item)
        {
            SetSlowMotion(false);
            if (!running) return;

            freeze.Record(false);
            EventBus<ItemMissed>.Publish(new ItemMissed(item.Data.Id, item.Data.IsTricky, practice: true));
            lessonItems.Remove(item);
            CheckItemsGone();
        }

        void OnSkillCompleted(int hits, int rounds)
        {
            var multiplier = scoring.ApplySkillReward(hits);
            skill.ShowResult(multiplier > 1f
                ? text.Format(TextKeys.SkillResult, hits, rounds, SkillCheckController.Format(multiplier),
                    scoring.Multiplier.SortsLeft)
                : text.Format(TextKeys.SkillNone, hits, rounds));
            skill.ShowMultiplier(scoring.Multiplier);
            Report(TutorialGoal.SkillCheckDone);
        }

        void OnFreezeUsed(FreezeUsed evt) => Report(TutorialGoal.FreezeUsed);
        void OnBinEmptied(BinEmptied evt) => Report(TutorialGoal.BinEmptied);
        void OnBinContaminated(BinContaminated evt) => Report(TutorialGoal.BinContaminated);

        // D89: cleaned: the batch's points come off the practice score (the bin shows "−N"), as in a level.
        void OnBinCleaned(WasteCategory category, BatchLoss loss)
        {
            if (!running || leaving) return;
            scoring.Forfeit(loss.Points);
            Report(TutorialGoal.BinCleaned);
        }
        void OnCatStopped() => Report(TutorialGoal.CatStopped);
        void OnBagOpened() => Report(TutorialGoal.BagOpened);

        // He got away with the item: the lesson starts again with a new one.
        void OnCatEscaped(FieldItem item)
        {
            if (!running) return;
            field.Remove(item);
            presenter.Stolen(item, text.Get(TextKeys.FeedbackMissed));
            Landed(item);
        }
        void OnNextClicked() => Report(TutorialGoal.Continue);

        // ---------------------------------------------------------------- lesson progress

        void Report(TutorialGoal what)
        {
            if (!running || leaving || nextLessonIn >= 0f) return;
            if (!sequence.Report(what)) return;
            if (sequence.GoalMet) view.HidePointer();
            TryAdvance();
        }

        void TryAdvance()
        {
            if (nextLessonIn >= 0f || !sequence.CanAdvance(lessonItems.Count)) return;
            var lesson = Lesson;
            // The last lesson ends at the door, not by itself.
            if (lesson != null && lesson.Goal == TutorialGoal.Door) return;
            nextLessonIn = config.NextLessonDelaySeconds;
        }

        // Every item of the lesson is gone: the lesson may now be done (clear the field), or it starts again because
        // its goal didn't happen (e.g. the player sorted the bottle right instead of trying the wrong bin), or, after
        // its tries, it is passed.
        void CheckItemsGone()
        {
            if (lessonItems.Count > 0 || nextLessonIn >= 0f) return;
            if (sequence.GoalMet)
            {
                TryAdvance();
                return;
            }
            var lesson = Lesson;
            if (lesson == null || !NeedsItems(lesson.Goal) || lastItems == null) return;

            if (sequence.Retry())
            {
                view.ShowBody(text.Get(string.IsNullOrEmpty(lesson.RetryKey) ? lesson.BodyKey : lesson.RetryKey));
                if (lesson.OfferToken && !skill.TokenShown) skill.Offer(config.TokenSeconds);
                SpawnItems(lesson, lastItems);
                Point();
            }
            else nextLessonIn = config.NextLessonDelaySeconds;
        }

        // ---------------------------------------------------------------- the door and leaving

        void OpenDoor()
        {
            if (room != null) room.OpenDoor(config.DoorOpenSeconds, config.DoorOpenDegrees);
            EventBus<TutorialDoorOpened>.Publish(new TutorialDoorOpened());
            // The button lies over the doorway as seen on screen; without the room (dioramas off), where it was saved.
            if (room != null && room.TryDoorwayRect(view.Space, out var rect)) view.ShowDoor(rect);
            else
            {
                var saved = view.DoorButtonRect;
                view.ShowDoor(saved != null ? new Rect(saved.anchoredPosition - saved.sizeDelta * 0.5f, saved.sizeDelta) : null);
            }
        }

        void OnDoorClicked()
        {
            if (!running || leaving || Lesson == null || Lesson.Goal != TutorialGoal.Door) return;
            store.Mark(true);
            EventBus<TutorialCompleted>.Publish(new TutorialCompleted());
            Leave(true);
        }

        void OnSkipHeld() => Leave(false);

        // Finished: through the door into the walkable town. Skipped: the town too, or back to How to Play when the
        // tutorial was opened from there.
        void Leave(bool finished)
        {
            if (leaving) return;
            leaving = true;
            running = false;
            if (!finished) store.Mark(false);
            SetSlowMotion(false);
            Time.timeScale = 1f;
            skill.Reset();
            cat.Reset();
            passer.Reset();
            binFill.Reset();
            view.HidePointer();

            if (!finished && route != null && route.TutorialFromHowToPlay)
            {
                route.ReturnToHowToPlay();
                scenes.Load(SceneNames.MainMenu);
                return;
            }
            route?.ReturnToTown(0);
            // D95: the loading card back to the town (the door, or Skip from the first Journey)
            if (route != null) scenes.Load(SceneNames.MainMenu, LoadingCards.Town(text));
            else scenes.Load(SceneNames.MainMenu);
        }

        void SetSlowMotion(bool on)
        {
            if (on)
            {
                if (Time.timeScale <= 0f) return;
                Time.timeScale = config.SlowMotionScale;
                slowMotion = true;
                return;
            }
            if (!slowMotion) return;
            slowMotion = false;
            // Not while paused (the pause menu or a skill check holds the game at 0 and restores it itself).
            if (Time.timeScale > 0f) Time.timeScale = 1f;
        }

        BinView BinFor(WasteCategory category)
        {
            foreach (var bin in bins)
                if (bin.Category == category) return bin;
            return null;
        }

        static bool Contains(IReadOnlyList<WasteCategory> list, WasteCategory category)
        {
            foreach (var c in list)
                if (c == category) return true;
            return false;
        }

        public void Dispose()
        {
            SetSlowMotion(false);
            presenter.Dropped -= OnDropped;
            presenter.Missed -= OnMissed;
            skill.Completed -= OnSkillCompleted;
            view.NextClicked -= OnNextClicked;
            view.SkipHeld -= OnSkipHeld;
            view.DoorClicked -= OnDoorClicked;
            EventBus<FreezeUsed>.Unsubscribe(OnFreezeUsed);
            EventBus<BinEmptied>.Unsubscribe(OnBinEmptied);
            EventBus<BinContaminated>.Unsubscribe(OnBinContaminated);
            binFill.Cleaned -= OnBinCleaned;
            cat.Escaped -= OnCatEscaped;
            cat.Stopped -= OnCatStopped;
            cat.Left -= Point;
            bag.Opened -= OnBagOpened;
            if (field != null) field.Spawned -= OnSpawned;
        }
    }
}
