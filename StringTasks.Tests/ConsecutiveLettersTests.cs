using StringTasks.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace StringTasks.Tests
{
    [TestFixture]
    public class ConsecutiveLettersTests
    {
        [Test]
        public void MaxConsecutiveLetters_EmptyString_ReturnsZero()
        {
            string input = "";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_SingleCharacter_ReturnsOne()
        {
            string input = "a";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveLetters_AllCharactersSame_ReturnsLength()
        {
            string input = "aaaaaa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(input.Length));
        }

        [Test]
        public void MaxConsecutiveLetters_AllCharactersDifferent_ReturnsOne()
        {
            string input = "abcdef";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveLetters_NullString_ReturnsZero()
        {
            string input = null;
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_MixedConsecutiveSequences_ReturnsMaximum()
        {
            string input = "aabbbbcccc";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveLetters_SequenceAtStart_ReturnsCorrectCount()
        {
            string input = "aaabcd";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_SequenceAtEnd_ReturnsCorrectCount()
        {
            string input = "abcddd";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_MultipleSequencesSameLength_ReturnsCorrectCount()
        {
            string input = "aabbccdd";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MaxConsecutiveLetters_TwoCharacters_ReturnsTwoWhenSame()
        {
            string input = "aa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MaxConsecutiveLetters_TwoCharacters_ReturnsOneWhenDifferent()
        {
            string input = "ab";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveLetters_ComplexPattern_ReturnsMaximum()
        {
            string input = "xyyyyzzzzzz";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(6));
        }

        [Test]
        public void MaxConsecutiveLetters_CaseSensitive_UpperCaseBreaksLowerCaseSequence()
        {
            string input = "aAaAaa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MaxConsecutiveLetters_LongSequence_ReturnsCorrectCount()
        {
            string input = new string('z', 100);
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(100));
        }

        [Test]
        public void MaxConsecutiveLetters_OnlyDigits_ReturnsZero()
        {
            string input = "123456";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_DigitsIgnoredBetweenLetters()
        {
            string input = "aaa111bbb";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_SpecialCharactersIgnored()
        {
            string input = "aaa!!!bbb";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_SpacesIgnored()
        {
            string input = "aaa bbb ccc";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_DigitAtStart_Ignored()
        {
            string input = "0aaaa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveLetters_DigitAtEnd_Ignored()
        {
            string input = "aaaa0";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveLetters_DigitsAmongLetters_Ignored()
        {
            string input = "aa11aa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MaxConsecutiveLetters_MixedNonLetterCharacters_OnlyCountLatinLetters()
        {
            string input = "a1a2a3aaaa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveLetters_NoIdenticalConsecutiveLetters_ReturnsOne()
        {
            string input = "a1b2c3d";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void MaxConsecutiveLetters_OnlyNonLetterCharacters_ReturnsZero()
        {
            string input = "123!@# $%^&*()";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_UpperCaseBreaksLowerCaseSequence()
        {
            string input = "AAaa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void MaxConsecutiveLetters_ConsecutiveIdenticalUpperCase_ReturnsCount()
        {
            string input = "AAAABBBB";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        // Tests with different alphabets - only Latin letters are counted
        [Test]
        public void MaxConsecutiveLetters_CyrillicAlphabet_Ignored()
        {
            string input = "aaaбббccc";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_OnlyCyrillicLetters_ReturnsZero()
        {
            string input = "аааббб";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_GreekAlphabet_Ignored()
        {
            string input = "aaaαααbbb";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_OnlyGreekLetters_ReturnsZero()
        {
            string input = "αααβββ";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_ArabicAlphabet_Ignored()
        {
            string input = "aaaأأأbbb";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_ChineseCharacters_Ignored()
        {
            string input = "aaa中中中bbb";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_JapaneseHiragana_Ignored()
        {
            string input = "aaaあああbbb";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(3));
        }

        [Test]
        public void MaxConsecutiveLetters_MixedLatinAndCyrillic_OnlyLatinCounted()
        {
            string input = "аа1ббaaaacc";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveLetters_LatinSurroundedByCyrillic_LatinCounted()
        {
            string input = "аaaaaббб";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(4));
        }

        [Test]
        public void MaxConsecutiveLetters_EntirelyCyrillic_ReturnsZero()
        {
            string input = "ааббббвв";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void MaxConsecutiveLetters_MixedMultipleAlphabets_OnlyLatinCounted()
        {
            string input = "ааaaαααaбббaa";
            int result = StringAnalizer.CountMaxConsecutiveLetters(input);
            Assert.That(result, Is.EqualTo(2));
        }
    }
}
