using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeBase.BasicCodes
{
    public class StaticClass
    {
        //Level2 problem 3-Check if string is rotation of another.
        //s1="abcd", s2="bcda"
        public static bool IsRotation(string s1, string s2)
        {
            string combined = s1 + s1;
            return combined.Contains(s2);
        }

        public static string StringCompression(string input) 
        {
            if (input == null || input == "")
                return input;

            char currentChar = input[0];
            int count = 1;
            StringBuilder Result = new StringBuilder();
            for(int i=1; i<input.Length; i++)
            {
                if (input[i] == currentChar)
                {
                    count++;
                }
                else
                {
                    Result.Append(currentChar);
                    if (count > 1)
                        Result.Append(count);

                    currentChar = input[i];
                    count = 1;
                }
            }

            Result.Append(currentChar);
            if (count > 1)
                Result.Append(count);

            return Result.Length < input.Length ? Result.ToString() : input;
        }
    } 
}
