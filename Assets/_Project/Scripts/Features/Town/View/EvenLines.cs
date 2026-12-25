using TMPro;
using UnityEngine;

namespace Recreo.Town
{
    /// Breaks a text that needs two lines where both come out about equally long, so no word stands alone on the second.
    public static class EvenLines
    {
        /// Writes the words into the label at its present letter size.
        public static void Write(TMP_Text label, string words)
        {
            label.text = words;
            label.ForceMeshUpdate();
            if (label.textInfo.lineCount == 2) label.text = Break(words, part => label.GetPreferredValues(part, Mathf.Infinity, Mathf.Infinity).x);
        }

        /// The words with a line break at the space that leaves the shortest longest line.
        public static string Break(string words, System.Func<string, float> width)
        {
            var best = -1;
            var shortest = float.MaxValue;
            for (var i = words.IndexOf(' '); i >= 0; i = words.IndexOf(' ', i + 1))
            {
                var longest = Mathf.Max(width(words.Substring(0, i)), width(words.Substring(i + 1)));
                if (longest >= shortest) continue;
                shortest = longest;
                best = i;
            }
            return best < 0 ? words : words.Substring(0, best) + "\n" + words.Substring(best + 1);
        }
    }
}
