using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Town
{
    /// A town spot's name chip (D91, 9 Dec 2026), in place of the spot's 3D signpost (the developer: the signs looked
    /// like "the default AI way" to mark a level). Since D92 (10 Dec 2026) it is the place's name hand-written on a torn
    /// paper strip, in the player's language, with no level number and no lock: a spot's chip only shows once its level is
    /// open (a locked spot keeps its tape, D78). After the name come its best stars once its level is finished, or a trophy
    /// and the best score once Challenge has been played. Tapping it walks the player to the spot (TownController). A
    /// WorldPointFollower on the same object keeps it over its spot's ChipAnchor. Passive: TownController fills it. Saved
    /// in the MainMenu scene under Screen_Town/TownCanvas/SpotChips (Recreo → Tools → Town → Build spot name chips).
    public class TownSpotChipView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text nameLabel;

        [Header("After the name")]
        [Tooltip("Shown once the spot's level is finished: holds the three stars.")]
        [SerializeField] GameObject starRow;
        [SerializeField] Image[] stars = new Image[3];
        // D97 (13 Dec 2026): the stars sit straight on the paper (until then on a small ink pill, in #E8B23E and #7A6650)
        [Tooltip("An earned star: a dark gold #B07414, 3.0:1 on the paper.")]
        [SerializeField] Color starEarned = new(0.690f, 0.455f, 0.078f, 1f);
        [Tooltip("A star not yet earned: the ink #2A1D11 at 30 %, faint on the paper (there but quiet).")]
        [SerializeField] Color starEmpty = new(0.165f, 0.114f, 0.067f, 0.302f);
        [Tooltip("Shown once Challenge has been played: the trophy and the best score.")]
        [SerializeField] GameObject bestRow;
        [SerializeField] TMP_Text bestScore;

        public event Action Clicked;

        void OnEnable()
        {
            if (button != null) button.onClick.AddListener(OnClick);
        }

        void OnDisable()
        {
            if (button != null) button.onClick.RemoveListener(OnClick);
        }

        void OnClick() => Clicked?.Invoke();

        public void Show(string displayName, SpotChip chip)
        {
            gameObject.SetActive(chip.Status != SpotChipStatus.Locked);
            if (nameLabel != null) nameLabel.text = displayName;
            if (starRow != null) starRow.SetActive(chip.Status == SpotChipStatus.Stars);
            if (chip.Status == SpotChipStatus.Stars && stars != null)
                for (var i = 0; i < stars.Length; i++)
                    if (stars[i] != null) stars[i].color = i < chip.Value ? starEarned : starEmpty;
            if (bestRow != null) bestRow.SetActive(chip.Status == SpotChipStatus.Best);
            if (bestScore != null && chip.Status == SpotChipStatus.Best) bestScore.text = chip.Value.ToString();
        }
    }
}
