using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The hint card (D128): the item's picture, an arrow, the picture of its right bin and one short reason, with a
    /// "Got it" button (or Space / Enter). It only shows things; HintController stops and restarts the game around it.
    public class HintView : MonoBehaviour
    {
        [SerializeField] Image itemPicture;
        [SerializeField] TMP_Text itemLabel;
        [SerializeField] Image binPicture;
        [SerializeField] TMP_Text binLabel;
        [SerializeField] TMP_Text reasonLabel;
        [SerializeField] Button okButton;

        bool open;

        /// The player has read it ("Got it", Space or Enter).
        public event Action Closed;

        void Awake() => okButton.onClick.AddListener(Close);

        void Update()
        {
            var keys = Keyboard.current;
            if (keys != null && (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame)) Close();
        }

        public void Show(Sprite item, string itemName, Sprite bin, string binName, string reason)
        {
            itemPicture.sprite = item;
            itemLabel.text = itemName;
            binPicture.sprite = bin;
            binLabel.text = binName;
            reasonLabel.text = reason;
            open = true;
            PopupPanel.SetOpen(gameObject, true);
        }

        void Close()
        {
            if (!open) return;
            open = false;
            PopupPanel.SetOpen(gameObject, false);
            Closed?.Invoke();
        }
    }
}
