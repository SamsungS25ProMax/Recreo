using NUnit.Framework;
using Recreo.Leaderboard;

namespace Recreo.Tests
{
    public class NicknameRulesTests
    {
        [TestCase("Ali")]
        [TestCase("Aisyah 2")]
        [TestCase("ABCDEFGHIJKL")] // 12, the longest allowed
        [TestCase("123")]
        public void ValidNicknames_AreAccepted(string nickname) => Assert.IsTrue(NicknameRules.IsValid(nickname));

        [TestCase(null)]
        [TestCase("")]
        [TestCase("Al")]            // 2, too short
        [TestCase("ABCDEFGHIJKLM")] // 13, too long
        [TestCase("   ")]
        public void WrongLengths_AreRejected(string nickname) => Assert.IsFalse(NicknameRules.IsValid(nickname));

        [TestCase("Ali!")]
        [TestCase("a_b_c")]
        [TestCase("ali@uitm")]
        [TestCase("<b>Ali</b>")]
        public void OtherCharacters_AreRejected(string nickname) => Assert.IsFalse(NicknameRules.IsValid(nickname));

        [Test]
        public void SpacesAtTheEnds_AreTrimmed_BeforeTheLengthCheck()
        {
            Assert.AreEqual("Ali", NicknameRules.Clean("  Ali  "));
            Assert.IsFalse(NicknameRules.IsValid("  Al  "));
            Assert.IsTrue(NicknameRules.IsValid("  ABCDEFGHIJKL  "));
        }
    }
}
