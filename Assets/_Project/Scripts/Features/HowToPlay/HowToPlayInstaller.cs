using System;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;
using UnityEngine;

namespace Recreo.HowToPlay
{
    public class HowToPlayInstaller : MonoBehaviour
    {
        [SerializeField] CategoryCatalog categories;
        [SerializeField] HowToPlayView view;
        [SerializeField] CategoryCardView[] cards;

        IDisposable controller;

        void Start()
        {
            var assigned = References.AllAssigned(this, (nameof(categories), categories), (nameof(view), view));
            assigned &= References.AllAssigned(this, nameof(cards), cards);
            if (!assigned) return;

            Services.TryGet<JourneyRoute>(out var route);
            controller = new HowToPlayController(view, cards, categories, Services.Get<ILocalizationService>(),
                Services.Get<ISceneLoader>(), route);
        }

        void OnDestroy() => controller?.Dispose();
    }
}
