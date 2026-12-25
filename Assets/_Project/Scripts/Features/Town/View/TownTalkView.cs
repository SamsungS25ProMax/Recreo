using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Town
{
    /// The talk's screen (D129), Talk under TownCanvas: the paper with what is said, the name on a piece of tape, up to
    /// three replies on the right and the close button. Passive: TalkController fills it and listens to it.
    public class TownTalkView : MonoBehaviour
    {
        const float ReplyFadeSeconds = 0.25f;
        const float ReplyGuardSeconds = 0.3f; // a quick tap on the line before must not pick a reply still fading in

        [Tooltip("Covers the whole screen under the rest: a tap anywhere goes on.")]
        [SerializeField] Button tapArea;
        [SerializeField] Button closeButton;
        [SerializeField] GameObject paper;
        [SerializeField] TMP_Text line;
        [Tooltip("The little arrow: a tap goes on.")]
        [SerializeField] GameObject arrow;
        [SerializeField] GameObject amyTape, youTape;
        [SerializeField] TMP_Text amyName, youName;
        [SerializeField] CanvasGroup replyGroup;
        [SerializeField] TalkReplyView[] replies;
        [Tooltip("The largest letters a reply may have; all three always have the same size.")]
        [SerializeField] float replySize = 50f;

        float letters, speed;
        int total;
        bool canGoOn, repliesShown;
        float repliesSince;

        public event Action Tapped, CloseClicked;
        public event Action<int> ReplyPicked;

        /// Letters are still appearing.
        public bool Typing => letters < total;

        void Awake()
        {
            for (var i = 0; i < replies.Length; i++)
            {
                var place = i;
                replies[i].Clicked += () =>
                {
                    if (Time.unscaledTime - repliesSince >= ReplyGuardSeconds) ReplyPicked?.Invoke(place);
                };
            }
        }

        void OnEnable()
        {
            tapArea.onClick.AddListener(OnTap);
            closeButton.onClick.AddListener(OnClose);
            HideReplies(); // each talk opens without the last one's replies
            replyGroup.alpha = 0f;
        }

        void OnDisable()
        {
            tapArea.onClick.RemoveListener(OnTap);
            closeButton.onClick.RemoveListener(OnClose);
        }

        void OnTap() => Tapped?.Invoke();
        void OnClose() => CloseClicked?.Invoke();

        public void SetShown(bool on) => gameObject.SetActive(on);

        public void SetNames(string amy, string you)
        {
            amyName.text = amy;
            youName.text = you;
        }

        /// Writes a line on the paper, letter by letter (`lettersPerSecond` 0: at once). `goesOn`: the arrow shows once
        /// it is written.
        public void Say(string words, bool byPlayer, float lettersPerSecond, bool goesOn)
        {
            paper.SetActive(true);
            amyTape.SetActive(!byPlayer);
            youTape.SetActive(byPlayer);
            EvenLines.Write(line, words);
            line.ForceMeshUpdate();
            total = line.textInfo.characterCount;
            speed = lettersPerSecond;
            letters = speed > 0f ? 0f : total;
            canGoOn = goesOn;
            Write();
        }

        /// Shows the whole line now.
        public void FinishLine()
        {
            letters = total;
            Write();
        }

        public void SetGoesOn(bool goesOn)
        {
            canGoOn = goesOn;
            Write();
        }

        public void HidePaper()
        {
            letters = total = 0;
            paper.SetActive(false);
        }

        void Write()
        {
            line.maxVisibleCharacters = Mathf.FloorToInt(letters);
            arrow.SetActive(canGoOn && !Typing);
        }

        void Update()
        {
            if (Typing)
            {
                letters = Mathf.Min(total, letters + speed * Time.unscaledDeltaTime);
                Write();
            }
            var fade = repliesShown ? 1f : 0f;
            replyGroup.alpha = MotionPreference.Reduced ? fade : Mathf.MoveTowards(replyGroup.alpha, fade, Time.unscaledDeltaTime / ReplyFadeSeconds);
        }

        /// Shows the replies, each with its look, all in letters of one size.
        public void ShowReplies(IReadOnlyList<(string words, ReplyLook look)> shown)
        {
            var size = replySize;
            for (var i = 0; i < replies.Length; i++)
            {
                if (i >= shown.Count)
                {
                    replies[i].Show(string.Empty, ReplyLook.Hidden);
                    continue;
                }
                replies[i].Show(shown[i].words, ReplyLook.Open); // measured while visible
                var label = replies[i].Label;
                label.enableAutoSizing = true;
                label.fontSizeMax = replySize;
                label.ForceMeshUpdate();
                size = Mathf.Min(size, label.fontSize);
            }
            for (var i = 0; i < Mathf.Min(replies.Length, shown.Count); i++)
            {
                replies[i].Label.enableAutoSizing = false;
                replies[i].Label.fontSize = size;
                replies[i].Show(shown[i].words, shown[i].look);
                EvenLines.Write(replies[i].Label, shown[i].words);
            }
            repliesSince = Time.unscaledTime;
            repliesShown = true;
            replyGroup.blocksRaycasts = true;
        }

        public void HideReplies()
        {
            repliesShown = false;
            replyGroup.blocksRaycasts = false;
        }
    }
}
