using NUnit.Framework;
using Recreo.Data;
using Recreo.Progress;

namespace Recreo.Tests
{
    public class RankTitleTests
    {
        TestData data;
        RankConfig ranks;

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            ranks = data.Ranks();
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        [TestCase(0, "rank.rookie")]
        [TestCase(2, "rank.rookie")]
        [TestCase(3, "rank.smartSorter")]
        [TestCase(5, "rank.smartSorter")]
        [TestCase(6, "rank.expert")]
        [TestCase(8, "rank.expert")]
        [TestCase(9, "rank.warrior")]
        public void Stars_GiveTheRightTitle_AtEveryBoundary(int stars, string expectedKey)
        {
            Assert.AreEqual(expectedKey, RankTitle.Key(stars, ranks));
        }

        [Test]
        public void Index_GoesUpWithEachTitle()
        {
            Assert.AreEqual(0, RankTitle.Index(0, ranks));
            Assert.AreEqual(1, RankTitle.Index(3, ranks));
            Assert.AreEqual(2, RankTitle.Index(6, ranks));
            Assert.AreEqual(3, RankTitle.Index(9, ranks));
        }

        [Test]
        public void TheDefaults_AllowNineStarsAtMost()
        {
            Assert.AreEqual(9, ranks.MaxStars);
        }
    }
}
