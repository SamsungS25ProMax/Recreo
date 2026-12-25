using System.Text.RegularExpressions;

namespace Recreo.Common
{
    /// Even-width digits for numbers that change while they are on screen (D96, 13 Dec 2026).
    /// Patrick Hand, the text font since D96, has digits of different widths (a "1" is narrower than a "7"), so a
    /// centred clock or a counting score would shift a little every time it changes. TextMeshPro's &lt;mspace&gt; tag
    /// gives every character inside it the same width, so each run of digits is wrapped in it and the letters around
    /// them keep their natural spacing. The labels need Rich Text on (TextMeshPro's default).
    public static class EvenDigits
    {
        /// The width of one digit, in em (the font size). Patrick Hand's widest digit, the 7, is 0.495 em.
        public const string Open = "<mspace=0.5em>";
        public const string Close = "</mspace>";

        static readonly Regex Digits = new("[0-9]+");

        /// A format with one {0} for a number: "Skor: {0}" becomes "Skor: &lt;mspace=0.5em&gt;{0}&lt;/mspace&gt;".
        public static string InFormat(string format) =>
            string.IsNullOrEmpty(format) ? format : format.Replace("{0}", Open + "{0}" + Close);

        /// A finished text: "1:05" becomes "&lt;mspace&gt;1&lt;/mspace&gt;:&lt;mspace&gt;05&lt;/mspace&gt;".
        public static string InText(string text) =>
            string.IsNullOrEmpty(text) ? text : Digits.Replace(text, m => Open + m.Value + Close);
    }
}
