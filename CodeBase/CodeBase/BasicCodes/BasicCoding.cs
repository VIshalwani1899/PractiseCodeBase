using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CodeBase.BasicCodes
{
    public class BasicCoding
    {
        // Reverse a string
        public void StringReverse()
        {
            Console.WriteLine("Enter name");
            string name = Console.ReadLine();
            char[] originalArray = name.ToCharArray();
            int left = 0, right = originalArray.Length - 1;
            while (left < right)
            {
                char temp = originalArray[right];
                originalArray[right] = originalArray[left];
                originalArray[left] = temp;

                left++;
                right--;
            }

            Console.WriteLine("Reversed string:" + new string(originalArray));
        }

        // Check if a string is a palindrome
        public void Palindrome()
        {
            Console.WriteLine("Enter String");
            string Value = Console.ReadLine();
            char[] OriginalArray = Value.ToCharArray();
            int left = 0, right = OriginalArray.Length - 1;

            while (left < right)
            {
                if (OriginalArray[right] == OriginalArray[left])
                {
                    left++;
                    right--;
                    //Console.WriteLine("left:" + left);
                    //Console.WriteLine("right:" + right);
                    continue;

                }
                else
                {
                    Console.WriteLine("NotPalindrome");
                    return;
                }

            }
            Console.WriteLine("Palindrome");
        }

        // Find the maximum value in an integer array
        //assign first value of array to max variable. because there can be negative values as well so 0 become invalid as max value. 
        public int FindMax()
        {
            Console.WriteLine("Enter Array Size:");
            int size = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter element 0");
            int[] array = new int[size];
            array[0] = Convert.ToInt32(Console.ReadLine());
            int max = array[0];

            for (int i = 1; i < size; i++)
            {
                Console.WriteLine($"Enter element {i}:");
                array[i] = Convert.ToInt32(Console.ReadLine());
                if (array[i] > max)
                {
                    max = array[i];
                }
            }

            return max;
        }


        public int FindMaxWithoutArray()
        {
            Console.WriteLine("Enter number of Values:");
            int size = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter element 0:");
            int max = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i < size; i++)
            {
                Console.WriteLine($"Enter element {i}");
                int current = Convert.ToInt32(Console.ReadLine());
                if (current > max)
                {
                    max = current;
                }
            }
            return max;
        }

        // Count vowels and consonants in a string
        public string findVowelsConsonants()
        {
            Console.WriteLine("Enter string");
            string vowel = "aeiou";
            string value = Console.ReadLine().ToLower();
            int vowels = 0, consonants = 0;
            foreach (char c in value)
            {
                if (char.IsLetter(c))
                {
                    if (vowel.Contains(c))
                    {
                        vowels++;
                    }
                    else
                    {
                        consonants++;
                    }
                }
            }

            return $"vowels are {vowels} and Consonants are {consonants}";
        }


        // Find the second largest element in an array
        public void secondhighestValue()
        {
            int[] arr = [2, 5, 1, 6, 8, 9];

            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    int temp = arr[i + 1];
                    arr[i + 1] = arr[i];
                    arr[i] = temp;
                }
            }

            Console.WriteLine("Sorted array:" + arr[arr.Length - 2]);

        }

        // Find the second largest element in an array
        public void findsecondhighest()
        {
            int[] arr = [2, 4, 6, 6, 9, 1];
            int first = int.MinValue;
            int second = int.MinValue;
            //Console.WriteLine(arr.ToList().Sort());
            foreach (int num in arr)
            {
                //if num is greater than first means second should become first  and first highest should be num
                if (num > first)
                {
                    second = first;
                    first = num;
                }
                else if (num > second && num != first)
                {
                    // we are in else means num is less than first and now checking for second
                    // if num  is greater then second means second should become num and that num should num should not be equals to first
                    second = num;
                }
            }

            if (second == int.MinValue)
            {
                Console.WriteLine("No second highest value found");
            }
            else
            {
                Console.WriteLine("Second highest value is :" + second);
            }

        }

        //Sort an array in ascending/descending order (without using LINQ)
        public void AscSort()
        {
            int[] arr = [1, 7, 2, 8, 0, 2, 3, 7, 9];

            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Ascending sort:" + string.Join(',', arr));
        }


        /// <summary>
        //Sort an array in ascending/descending order (without using LINQ)
        /// </summary>
        public void DescSort()
        {
            int[] arr = [5, 2, 15, 24, 2, 5, 0];

            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] < arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Desc Sort:" + String.Join(',', arr));
        }

        //Are Anagrams
        // Check if two strings are anagrams
        public bool Anagrams(string val1, string val2)
        {
            val1 = val1.Replace(" ", "").ToLower();
            val2 = val2.Replace(" ", "").ToLower();

            char[] arr1 = val1.ToCharArray();
            char[] arr2 = val2.ToCharArray();

            if (val1.Length != val2.Length)
                return false;

            SortArray(arr1);
            SortArray(arr2);

            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] != arr2[i])
                {
                    return false;
                }
            }

            return true;
        }

        private void SortArray(char[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        char temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }
        public string RemoveDuplicate()
        {
            Console.WriteLine("Enter value to remove duplicate");
            string value = Console.ReadLine();
            string result = "";
            foreach (char c in value)
            {
                if (!result.Contains(c))
                {
                    result += c;
                }
            }
            return result;
        }

        //time complexity O(1)
       public string RemoveDuplicateOptimize()
        {
            Console.WriteLine("enter value to remove duplicate");
            string Input = Console.ReadLine();

            if(Input != null)
            {
                HashSet<char> unique = new HashSet<char>();
                StringBuilder Result = new StringBuilder();

                foreach(char c in Input)
                {
                    if (unique.Add(c))
                    {
                        Result.Append(c);
                    }
                }
                return Result.ToString();
            }
            return "Please enter value";
            
        }

        //iterative non recursice solution
        //O(n) time, O(1) space.
        public int factorial()
        {
            Console.WriteLine("Enter number:");
            int Number = Convert.ToInt32(Console.ReadLine());
            if(Number < 0)
            {
                throw new ArgumentException("Factorial is not defined for negative numbers");
            }
            int result = 1;
            for(int i=2; i<= Number; i++)
            {
                result *= i;
            }
            return result;
        }

        //find factorial using recursive
        public int RecursiveFactorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Factorial is not defined for negative numbers");
            }

            if(n ==0 || n == 1)
            {
                return 1;
            }

            return n * RecursiveFactorial(n - 1);
        }

        //fibonacci series- iteration
        
        public void Fibonacci()
        {
            Console.WriteLine("Enter Number");
            int number = Convert.ToInt32(Console.ReadLine());

            int a = 0;
            int b = 1;
            if (number == 0)
            {
                Console.WriteLine(0);
                return;
            }
            if (number == 1)
            {
                Console.WriteLine(1);
            }
            
            for(int i=0; i<= number; i++)
            {
                int next = a + b;
                Console.WriteLine(a + " ");
                a = b;
                b = next;
            }

        }

        public void Prime()
        {
            Console.WriteLine("Enter number");
            int num =Convert.ToInt32(Console.ReadLine());
            if (num <= 1)
            {
                Console.WriteLine("Not Prime");
                return;
            }
            for(int i=2; i < num; i++)
            {
                if(num % i == 0)
                {
                    Console.WriteLine("Not Prime");
                    return;
                }
            }
            Console.WriteLine("Prime");
        }

        public void SumOfDigits()
        {
            Console.WriteLine("Enter Number");
            int number= Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            //Console.WriteLine(number % 10);
            while(number != 0)
            {
                int digit = number % 10;
                sum += digit;
                number = number / 10;
            }
            Console.WriteLine("Sum of digits:"+ sum);
        }

        public void SwapWithoutThirdVar()
        {
            Console.WriteLine("Enter Number 1:");
            int a= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Number 2:");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"before a{a}, b{b}");

            a = a + b; //10+20
            b = a - b; //10-20
            a = a - b;
            Console.WriteLine($"after a{a}, b{b}");
        }


        public void RightAngleTriangle()
        {
            Console.WriteLine("Enter Number:");
            int num= Convert.ToInt32(Console.ReadLine());
            
            for(int i = 1;i <= num; i++)
            {
                for (int j =1; j <= i; j++) 
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

       }

        public void LeftAngleTriangle()
        {
            Console.WriteLine("Enter Number:");
            int num = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= num - i; j++)
                {
                    Console.Write(" ");
                }
                for (int k= 1; k<=i;k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }
            //for (int i = 1; i <= num; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}


        }

        public void CountWords()
        {
            string val= Console.ReadLine();
            string[] temp = val.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine(temp.Length);
            
        }

        public void CountWordsManual()
        {
            Console.WriteLine("Enter string to count the words:");
            string val = Console.ReadLine();

            int count = 0;
            bool inWord = false;

            for(int i=0; i < val.Length; i++)
            {
                if (val[i] !=' ' && val[i] != '\t')
                {
                    if (!inWord)
                    {
                        inWord = true;
                        count++;
                    }
                }
                else
                {
                    inWord = false;
                }
            }
            Console.WriteLine($"Count is:{count}");
        }

        //first non repeated letter
       public char? findFirstNonRepeatedLetter()
        {
            string val = "sbfsdhfsdfsjksas";
            Dictionary<char, int> charcount = new Dictionary<char, int>();
            foreach(char c in val)
            {
                if (charcount.ContainsKey(c))
                {
                    charcount[c]++;
                }
                else
                {
                    charcount[c] = 1;
                }
            }

            foreach(char c in val)
            {
                if (charcount[c] == 1)
                {
                    return c;
                }
            }
            return null;
        }

        public void FindPair()
        {
            Console.WriteLine("How many numbers in array?");
            int num = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[num];
            for(int i=0; i< num; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }


            Console.WriteLine("Enter number to find the pair for:");
            int target = Convert.ToInt32(Console.ReadLine());

            //HashSet<int> seen 
            

        }

        public void findallpairs()
        {
            Console.WriteLine("Enter the size of array:");
            int num = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[num];
            for (int i=0; i< num; i++) {
                arr[i] = Convert.ToInt32(Console.ReadLine());
;            }

            Console.WriteLine("Enter Target Number");
            int target = Convert.ToInt32(Console.ReadLine());

            for(int i=0; i< num-1; i++)  // time complexity : O(n^2)
            {
                for(int j=i+1; j < num; j++)  //to avoid duplicate pairs j=i+1 and if want duplicate pairs we can go with j=1
                {
                    if (arr[i]+ arr[j] == target)
                    {
                        Console.WriteLine($"{arr[i]},{arr[j]}");
                    }
                }
            }
        }

        public void FindPairs()   //using hashset time complexity : O(n)
        {
            Console.WriteLine("Enter array size:");
            int size = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[size];
            for(int i = 0;i< size; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("enter target number");
            int target = Convert.ToInt32(Console.ReadLine());
            HashSet<int> seen = new HashSet<int>();
            HashSet<string> print = new HashSet<string>();
            Console.WriteLine("pair found");
            foreach (int num in arr)
            {
                int complement = target - num;
                if (seen.Contains(complement))
                {
                    int left = int.Min(num, complement);
                    int right = int.Max(num, complement);
                    string pair = $"{left},{right}";
                    if (!print.Contains(pair))
                    {
                        Console.WriteLine(pair);
                        print.Add(pair);
                    }
                }
                else
                {
                    seen.Add(complement);
                }

            }
        }


        
        //Level2 problem 3-Check if string is rotation of another.
        public bool IsRotation(string s1, string s2)
        {
            if (s1.Length != s2.Length)
                return false;

            string combined = s1 + s1;
            return combined.Contains(s2);
        }
 

        //Reverse words in a Sentence(not charecters)
        public string ReverseWords(string Input)
        {
            if (String.IsNullOrWhiteSpace(Input))
                return Input;

            string[] arr = Input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            Array.Reverse(arr);
            return String.Join(" ", arr);
        }

        //Reverse words in sentence (not charecters)
        public string ReverseWordsManual(string input)
        {
            if(input == null || input == " ")
            {
                return "Empty string";
            }
            List<string> Words = new List<string>();
            //string currentword;
            StringBuilder currentword = new StringBuilder();
            foreach(char c in input)
            {
                if(c != ' ')
                {
                    currentword.Append(c);
                }
                else
                {
                    if(currentword.Length > 0)
                    {
                        Words.Add(currentword.ToString());
                        currentword.Clear();
                    }
                }
            }
            // Add the last word if it exists
            if (currentword.Length > 0)
            {
                Words.Add(currentword.ToString());
            }


            Console.WriteLine(String.Join(" ", Words));

            string[] arr = new string[Words.Count];

            int left = 0;
            int right = Words.Count-1;

            Console.WriteLine("right:" + Words[4]);

            while(left <= right)
            {
                arr[left] = Words[right];
                arr[right] = Words[left];
                left++;
                right--;
            }

            return String.Join(" ", arr);
        }


        //Custom string compression
        public string StringCompression(string input)
        {
            
            if (input == "")
                return input;

            char currentChar = input[0];
            int count = 1;
            StringBuilder Result = new StringBuilder();

            for(int i=1; i < input.Length; i++)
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

            return Result.ToString();
        }

        //move zeroes to the end without changing the order.
        //we will achive this using two pointers
        //one will hold the postion of non zero elements
        //and other will iterate the array
        public void RearrangeArray(int[] arr)
        {
            int pos = 0;
            if (arr.Length <= 0)
                Console.WriteLine("not found");

            for(int i=0;i<arr.Length; i++)
            {
                if (arr[i] != 0)
                {
                    arr[pos] = arr[i];
                    pos++;
                }
            }

            while(pos < arr.Length)
            {
                arr[pos] = 0;
                pos++;
            }

            //Console.WriteLine("[{0}]",String.Join(", ", arr));
            arr.ToList().ForEach(i => Console.Write(i));
        }


        //Find duplicate elements in an array
        public void FindDuplicateElements()
        {
            int[] arr = { 2, 5, 2, 2, 5, 6, 7, 8, 5 };

            var duplicateElements = arr.GroupBy(x => x).Where(x => x.Count() > 1).Select(x => x.Key);
           
            foreach(var a in duplicateElements)
            {
                Console.WriteLine(a);
            }
             
        }

        public void FindDuplicateElementswithoutHashset(int[] nums)
        {
            Dictionary<int, int> frequency = new Dictionary<int, int>();
            List<int> Duplicate = new List<int>();

            foreach(int num in nums)
            {
                if (frequency.ContainsKey(num))
                {
                    frequency[num]++;
                    if (frequency[num] == 2)
                    {
                        Duplicate.Add(num);
                    }
                }
                else
                {
                    frequency[num] = 1;
                }

            }

            Console.WriteLine(String.Join(" ", Duplicate));
        }

        public void FindDuplicateWithHashset(int[] nums)
        {
            HashSet<int> seen = new HashSet<int>();
            HashSet<int> Duplicate = new HashSet<int>();

            foreach(int num in nums)
            {
                if (!seen.Add(num))
                {
                    Duplicate.Add(num);
                }
            }

            Console.WriteLine(String.Join(" ", Duplicate));
        }

        //find missing number in an array from 1 to N
        public void findMissingNumber(int[] nums)
        {
            int n = nums.Length + 1;
            int expectedsum = n * (n + 1) / 2;
            int actualsum = 0;
            foreach(int num in nums)
            {
                actualsum += num;
            }
            Console.WriteLine(expectedsum - actualsum);
        }

        //find frequency of elements in string without dictionary
        public void FindFrequencyOfCharWithoutDict(string input)
        {
            //using ascii 256
            int[] freq = new int[256];
            foreach(int num in input)
            {
                freq[num]++;
            }

            for(int i=0; i < freq.Length; i++)
            {
                if (freq[i] > 0)
                {
                    Console.WriteLine($"{(char)i}: {freq[i]}");
                }
            }
        }

        //find frequency of charecters in a string with dict
        public void FindFreqOfCharWithDict(string input)
        {
            Dictionary<char, int> dict = new Dictionary<char, int>();

            foreach(char c in input)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]++;
                }
                else
                {
                    dict[c] = 1;
                }
            }

            foreach(var pair in dict)
            {
                Console.WriteLine($"{pair.Key}:{pair.Value}");
            }
        }

        public void findLongestLengthWord(string input)
        {
            string longestword = "";
            string currentword = "";
            for(int i = 0; i < input.Length; i++)
            {
                char ch = input[i];
                if (ch != ' ')
                {
                    currentword += ch;
                }
                else
                {
                    if(currentword.Length> longestword.Length)
                    {
                        longestword = currentword;
                    }
                    currentword = "";
                }
            }

            if(currentword.Length> longestword.Length)
            {
                longestword = currentword;
            }
            Console.WriteLine(longestword);
        }

        public void findlongestwordusinglinq(string input)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string longestword = "";

            foreach(string word in words)
            {
                if(word.Length > longestword.Length)
                {
                    longestword = word;
                }
            }
            Console.WriteLine(longestword);
        }


        public void sumof3consecutivenumbers()
        {
            int[] arr= { 2, 5, 7, 8, 2, 3, 5, 8, 9, 1 };

            
            int maxsum = int.MinValue;
            for(int i=0; i < arr.Length - 2; i++)
            {
                int currentsum = arr[i] + arr[i + 1] + arr[i + 2];
                if(currentsum> maxsum)
                {
                    maxsum = currentsum;
                }
            }

            Console.WriteLine("Maxsum is:" +maxsum); 

        }

        public void test()
        {
            string name = "vishal";
            char[] arr = name.ToCharArray();
            int left = 0;
            int right = arr.Length - 1;
            while(left< right)
            {
                char temp = arr[right];
                arr[right] = arr[left];
                arr[left] = temp;
                left++;
                right--;
            }

            Console.WriteLine(new String(arr));
        }

        //11. Print All Substrings of a Given String



        public void DataType() {
            Console.WriteLine(Convert.ToInt32(null));  //this returns 0 when it is null
            //Console.WriteLine(Convert.ToInt32("anc")); //throws FormatException
            Console.WriteLine(int.TryParse("123", out int result)); // int.TryParse only works with string
        }


    }
}


//Console.WriteLine("enter number");
//int number = Convert.ToInt32(Console.ReadLine());

//int a = 0;
//int b = 1;
//if (number == 0)
//    Console.WriteLine(0);
//if (number == 1)
//    Console.WriteLine(1);

//for (int i = 0; i < number; i++)
//{
//    int next = a + b;
//    Console.WriteLine(a + " ");
//    a = b;
//    b = next;
//}
