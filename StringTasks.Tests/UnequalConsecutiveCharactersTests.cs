using NUnit.Framework;
using StringTasks;
using StringTasks.Services;

namespace StringTasks.Tests
{
    [TestFixture]
    public class UnequalConsecutiveCharactersTests
    {
        [Test]
        public void CountMaxUnequalConsecutiveCharacters_NullInput_ReturnsZero()
        {
            string input = null;

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_EmptyString_ReturnsZero()
        {
            string input = "";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_SingleCharacter_ReturnsOne()
        {
            string input = "a";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_TwoCharactersSame_ReturnsOne()
        {
            string input = "aa";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_TwoCharactersDifferent_ReturnsTwo()
        {
            string input = "ab";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_AllIdenticalCharacters_ReturnsOne()
        {
            string input = "aaaaaa";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_AllDifferentCharacters_ReturnsInputLength()
        {
            string input = "abcdef";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_TwoCharacterAlternating_ReturnsInputLength()
        {
            string input = "ababab";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_LongestSequenceAtStart_ReturnsCorrectCount()
        {
            string input = "abcdeaa";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_LongestSequenceAtEnd_ReturnsCorrectCount()
        {
            string input = "aabcdef";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_LongestSequenceInMiddle_ReturnsCorrectCount()
        {
            string input = "zzabcdefxx";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(8));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_MultipleEqualGroups_ReturnsLongestGroup()
        {
            string input = "aaabbbccc";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_VaryingGroupSizes_ReturnsLongestGroup()
        {
            string input = "aabbbbccdd";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_NumericCharacters_ReturnsCorrectCount()
        {
            string input = "1223334444";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_SpecialCharacters_ReturnsInputLength()
        {
            string input = "!@#$%";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_WithWhitespace_ReturnsCorrectCount()
        {
            string input = "a b c d";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_MixedAlphanumeric_ReturnsCorrectCount()
        {
            string input = "a1b2c3";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void CountMaxUnequalConsecutiveCharacters_MixedCase_ReturnsInputLength()
        {
            string input = "AaBbCc";

            int result = StringAnalizer.CountMaxUnequalConsecutiveCharacters(input);

            Assert.That(result, Is.EqualTo(6));
        }
    }
}
