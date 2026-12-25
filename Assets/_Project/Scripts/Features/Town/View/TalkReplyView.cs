using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Town
{
    public enum ReplyLook { Open, Wrong, Right, Hidden }

    /// One reply the player can pick in the talk with Amy (D129): kraft while it can be picked, grey with a cross once it
    /// was wrong, green with a tick when it was right.
    public class TalkReplyView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image board;
        [SerializeField] TMP_Text label;
        [SerializeField] Image mark;
        [SerializeField] Sprite cross, tick;
        [SerializeField] Color open = Color.white, wrong = Color.grey, right = Color.green, ink = Color.black, wrongInk = Color.black, rightInk = Color.white;

        public event Action Clicked;

        public TMP_Text Label => label;

        void OnEnable() => button.onClick.AddListener(OnClick);
        void OnDisable() => button.onClick.RemoveListener(OnClick);
        void OnClick() => Clicked?.Invoke();

        public void Show(string words, ReplyLook look)
        {
            gameObject.SetActive(look != ReplyLook.Hidden);
            label.text = words;
            board.color = look == ReplyLook.Wrong ? wrong : look == ReplyLook.Right ? right : open;
            label.color = mark.color = look == ReplyLook.Wrong ? wrongInk : look == ReplyLook.Right ? rightInk : ink;
            mark.gameObject.SetActive(look is ReplyLook.Wrong or ReplyLook.Right);
            mark.sprite = look == ReplyLook.Right ? tick : cross;
            button.interactable = look == ReplyLook.Open;
        }
    }
}
