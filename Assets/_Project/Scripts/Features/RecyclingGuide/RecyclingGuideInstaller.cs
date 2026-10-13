using System;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.RecyclingGuide
{
    public class RecyclingGuideInstaller : MonoBehaviour
    {
        [SerializeField] WasteItemCatalog items;
        [SerializeField] CategoryCatalog categories;
        [SerializeField] RecyclingGuideView view;

        IDisposable controller;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(items), items), (nameof(categories), categories),
                    (nameof(view), view))) return;

            controller = new RecyclingGuideController(view, items, categories, Services.Get<IRecyclingGuideStore>(),
                Services.Get<ILocalizationService>(), Services.Get<ISceneLoader>());
        }

        void OnDestroy() => controller?.Dispose();
    }
}
