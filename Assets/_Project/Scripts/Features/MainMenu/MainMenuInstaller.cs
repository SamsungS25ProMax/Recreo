using System;
using Recreo.Core;
using UnityEngine;

namespace Recreo.MainMenu
{
    public class MainMenuInstaller : MonoBehaviour
    {
        [SerializeField] MainMenuView view;

        IDisposable controller;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(view), view))) return;

            controller = new MainMenuController(view, Services.Get<ISceneLoader>(), Services.Get<ILocalizationService>());
        }

        void OnDestroy() => controller?.Dispose();
    }
}
