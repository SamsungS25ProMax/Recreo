using System;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    public class ScoreController : IDisposable
    {
        readonly ScoreModel model;
        readonly HudView view;
        readonly ILocalizationService text;

        public ScoreController(ScoreModel model, HudView view, ILocalizationService text)
        {
            this.model = model;
            this.view = view;
            this.text = text;

            model.Changed += Show;
            Show(model.Value);
        }

        void Show(int score) => view.ShowScore(text.Format(TextKeys.HudScore, score));

        public void Dispose() => model.Changed -= Show;
    }
}
