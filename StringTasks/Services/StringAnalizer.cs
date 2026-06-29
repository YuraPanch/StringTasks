using System;
using System.Collections.Generic;
using System.Text;

namespace StringTasks.Services
{
    public class StringAnalizer
    {
        public static int CountMaxUnequalConsecutiveCharacters(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }

            int maxCount = 0;
            int currentCount = 1;

            for (int i = 1; i < input.Length; i++)
            {
                if (input[i] != input[i - 1])
                {
                    currentCount++;
                }
                else
                {
                    maxCount = Math.Max(maxCount, currentCount);
                    currentCount = 1;
                }
            }

            maxCount = Math.Max(maxCount, currentCount);
            return maxCount;
        }

        public static int CountMaxConsecutiveLetters(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }

            int maxCount = 0;
            int currentCount = 0;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
                {
                    if (i == 0 || input[i] == input[i - 1])
                    {
                        currentCount++;
                    }
                    else
                    {
                        maxCount = Math.Max(maxCount, currentCount);
                        currentCount = 1;
                    }

                }
                else
                {
                    maxCount = Math.Max(maxCount, currentCount);
                    currentCount = 0;
                }
            }
            
            maxCount = Math.Max(maxCount, currentCount);
            return maxCount;
        }

        public static int CountMaxConsecutiveDigits(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }

            int maxCount = 0;
            int currentCount = 0;
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c >= '0' && c <= '9')
                {
                    if (i == 0 || input[i] == input[i - 1])
                    {
                        currentCount++;
                    }
                    else
                    {
                        maxCount = Math.Max(maxCount, currentCount);
                        currentCount = 1;
                    }
                }
                else
                {
                    maxCount = Math.Max(maxCount, currentCount);
                    currentCount = 0;
                }
            }
            maxCount = Math.Max(maxCount, currentCount);
            return maxCount;
        }
    }
}
