using System;
using Recreo.Common;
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
        [Tooltip("The menu scene's screens (D70): Back shows the main menu screen.")]
        [SerializeField] MenuScreens screens;

        IDisposable controller;

        // D70: the screen is a panel of the menu scene, switched on when shown and off when hidden. Its controller is
        // built each time it is shown, so it always shows the saved progress as it is now (as when it was a scene).
        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(items), items), (nameof(categories), categories),
                    (nameof(view), view), (nameof(screens), screens))) return;

            controller = new RecyclingGuideController(view, items, categories, Services.Get<IRecyclingGuideStore>(),
                Services.Get<ILocalizationService>(), screens);
        }

        void OnDisable()
        {
            controller?.Dispose();
            controller = null;
        }
    }
}
