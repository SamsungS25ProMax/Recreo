namespace Recreo.Leaderboard
{
    /// What counts as a nickname for the Challenge leaderboard (D41): 3 to 12 characters after trimming, only letters,
    /// numbers and spaces. It is a nickname, not a real name, and stays on the device.
    public static class NicknameRules
    {
        public const int MinLength = 3;
        public const int MaxLength = 12;

        /// The nickname as it is saved: spaces at the start and end removed.
        public static string Clean(string raw) => (raw ?? string.Empty).Trim();

        public static bool IsValid(string raw)
        {
            var name = Clean(raw);
            if (name.Length < MinLength || name.Length > MaxLength) return false;

            foreach (var c in name)
            {
                if (!char.IsLetterOrDigit(c) && c != ' ') return false;
            }
            return true;
        }
    }
}
