using NUnit.Framework;
using StringTasks.Services;

namespace StringTasks.Tests
{
    [TestFixture]
    public class ConsecutiveDigitsTests
    {
        [Test]
        public void MaxConsecutiveDigits_NullInput_ReturnsZero()
        {
            string input = null;

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveDigits_EmptyInput_ReturnsZero()
        {
            string input = "";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveDigits_SingleDigit_ReturnsOne()
        {
            string input = "7";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveDigits_TwoDigitsSame_ReturnsTwo()
        {
            string input = "44";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MaxConsecutiveDigits_TwoDigitsDifferent_ReturnsOne()
        {
            string input = "45";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveDigits_AllDigitsDifferent_ReturnsOne()
        {
            string input = "0123456789";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveDigits_AllDigitsSame_ReturnsLength()
        {
            string input = new string('3', 20);

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(20));
        }

        [Test]
        public void MaxConsecutiveDigits_MultipleGroups_ReturnsMaxGroupLength()
        {
            string input = "11122333344555";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveDigits_DigitsSeparatedByLetters_ResetsCount()
        {
            string input = "aaa111bbb22ccc3333";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveDigits_NonDigitDelimiters_ResetBetweenGroups()
        {
            string input = "11-1111;111";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveDigits_SequenceAtStart_ReturnsCorrect()
        {
            string input = "55555abc22";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void MaxConsecutiveDigits_SequenceAtEnd_ReturnsCorrect()
        {
            string input = "11abc7777777";

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(7));
        }

        [Test]
        public void MaxConsecutiveDigits_LongRun_PerformanceBoundary()
        {
            string input = new string('9', 1000);

            int result = StringAnalizer.CountMaxConsecutiveDigits(input);

            Assert.That(result, Is.EqualTo(1000));
        }
    }
}
