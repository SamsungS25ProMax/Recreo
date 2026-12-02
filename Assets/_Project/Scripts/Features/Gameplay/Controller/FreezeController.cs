using System;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The Freeze power-up on the play field (D53), for the levels and Challenge mode alike: SortingController and
    /// ChallengeController report each judged sort or miss, the HUD's Freeze button (or the F key) uses a charge, and
    /// while it runs the item field holds every item's countdown and the presenter tints their outlines icy blue. Since
    /// D57 the button shows all the time a level or run is played, with a ring that fills towards the next Freeze
    /// (greyed until full) and drains while one runs. The rules are in FreezeCharge; the numbers in PlayFieldConfig.
    public class FreezeController : IDisposable
    {
        readonly PlayFieldConfig look;
        readonly HudView hud;
        readonly ItemFieldPresenter presenter;
        FreezeCharge freeze;
        ItemField field;

        public FreezeController(PlayFieldConfig look, HudView hud, ItemFieldPresenter presenter)
        {
            this.look = look;
            this.hud = hud;
            this.presenter = presenter;

            hud.FreezeClicked += OnFreezeClicked;
            Reset(null);
        }

        /// A new level or run (field), or none (between them): no charge, nothing frozen.
        public void Reset(ItemField newField)
        {
            field = newField;
            freeze = new FreezeCharge(look.FreezeStreak, look.FreezeMaxCharges, look.FreezeSeconds);
            Apply();
        }

        /// A judged sort or a miss (see FreezeCharge.Record).
        public void Record(bool firstTryCorrect)
        {
            if (freeze.Record(firstTryCorrect)) EventBus<FreezeCharged>.Publish(new FreezeCharged());
            Apply();
        }

        /// The tutorial's Freeze lesson (D81): a charge ready now, the button bright and pulsing.
        public void Grant()
        {
            if (freeze.Grant()) EventBus<FreezeCharged>.Publish(new FreezeCharged());
            Apply();
        }

        /// Every frame while the level or run is played (game time).
        public void Tick(float deltaSeconds)
        {
            if (!freeze.Active) return;

            freeze.Tick(deltaSeconds);
            Apply();
        }

        void OnFreezeClicked()
        {
            if (field == null || field.IsStopped || !freeze.Use()) return;

            EventBus<FreezeUsed>.Publish(new FreezeUsed());
            Apply();
        }

        void Apply()
        {
            if (field != null) field.Frozen = freeze.Active;
            presenter.SetFrozen(freeze.Active);
            hud.SetFreezeLook(look.FreezeLiquidColor, look.FreezeSurfaceColor, look.FreezeWaveHeight, look.FreezeReadyGlowColor);
            if (field == null || freeze.Off)
                hud.ShowFreeze(FreezeMeter.Hidden);
            else if (freeze.Active)
                hud.ShowFreeze(new FreezeMeter(true, false, freeze.SecondsLeft / freeze.Seconds,
                    Mathf.CeilToInt(freeze.SecondsLeft).ToString()));
            else
                hud.ShowFreeze(new FreezeMeter(true, freeze.Charges > 0, freeze.Progress, null));
        }

        public void Dispose() => hud.FreezeClicked -= OnFreezeClicked;
    }
}
