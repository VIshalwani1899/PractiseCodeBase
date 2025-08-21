using CodeBase.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeBase.BasicCodes
{
    internal class PractiseClass
    {
        public void Fibonacci()
        {
            Console.WriteLine("Enter number to find fibonacci series");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num == 0)
            {
                Console.WriteLine(0);
                return;
            }
            else if (num == 1)
            {
                Console.WriteLine(1);
                return;
            }

            int a = 0, b = 1;

            for (int i = 0; i < num; i++)
            {
                Console.WriteLine(a + " ");
                int next = a + b;
                a = b;
                b = next;
            }

        }

        public void ReverseStringInBuilt()
        {
            string name = "vishal";
            name = new String(name.Reverse().ToArray());
            Console.WriteLine(name);
        }

        public void reverse()
        {
            string name = "vishalwani";
            char[] arr = name.ToCharArray();
            int left = 0, right = arr.Length - 1;
            while (left < right)
            {
                char temp = arr[right];
                arr[right] = arr[left];
                arr[left] = temp;

                left++;
                right--;
            }

            Console.WriteLine(new String(arr));
        }

        public void ReverseStringManual()
        {
            string name = "vishal"; //lahsiv

            char[] arr = name.ToCharArray();
            int left = 0, right = arr.Length - 1;
            while (left < right)
            {
                char temp = arr[right];
                arr[right] = arr[left];
                arr[left] = temp;

                left++;
                right--;
            }

            for (int i = 0; i < arr.Length; i += 2) //to skip alternate chareters
            {
                Console.WriteLine(arr[i]);
            }
            //Console.WriteLine(String.Join("", arr));
            //Console.WriteLine(new String(arr));
        }

        //explicitly mentioned IEnumerable. here we can only use available methods of IEnumerable not list
        public void Enumerable() {

            IEnumerable<int> data = new List<int> { 1, 2, 7, 4, 2, 14, 67, 8 };

            foreach (var d in data) {
                Console.WriteLine(d);
            }
        }

        //public testlistwithout explicily mentioning Inumerable. so here we can use List<T> methods 
        public void TestList()
        {
            //var name = new List<int> { 2, 4, 5, 7, 8, 9, 4, 3, 2, 3 };
            List<int> name = new List<int> { 2, 4, 5, 7, 8, 9, 4, 3, 2, 3 };
            Console.WriteLine(name.Remove(2));
            Console.WriteLine(name.Remove(2));
            Console.WriteLine(name.Remove(2));
            name.Add(1);
            foreach (var n in name)
            {
                Console.WriteLine(n);
            }
        }


        public void findmax()
        {
            int[] arr = { 2, 4, 6, 8, 3, 10, 3 };
            int maxnum = int.MinValue;
            for(int i = 0; i < arr.Length; i++)
            {
                int currentnum = arr[i];
                if(currentnum > maxnum)
                {
                    maxnum = currentnum;
                }
            }

            Console.WriteLine(maxnum);
        }
        //LINQ with objects

        public void findvowelsandcons()
        {
            string name = "absbchseioufsnas";
            string vow = "aeiou";
            int vowels = 0;
            int consonants = 0;
            foreach(char n in name)
            {
                if (Char.IsLetter(n))
                {
                    if (vow.Contains(n))
                    {
                        vowels++;
                    }
                    else
                    {
                        consonants++;
                    }
                }
            }
            Console.WriteLine($"Vowels are:{vowels} & Consonants are: {consonants}");
        }


        public void findfirstnonrepeated()
        {
            string val = "sbfsdhfsdfsjksas";
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach(char c in val)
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

            foreach(char c in val)
            {
                if (dict[c] == 1)
                {
                    Console.WriteLine(c);
                    return;
                }
            }
        }

        public void compression()
        {
            string val = "aaabbbbccc";
            char currentchar = val[0];
            Console.WriteLine(currentchar);
            int count = 1;
            StringBuilder result = new StringBuilder();
            for(int i=1; i<val.Length;i++)
            {
                if (currentchar == val[i])
                {
                    count++;
                }
                else
                {
                    result.Append(currentchar);
                    if (count > 1)
                    {
                        result.Append(count.ToString());
                    }
                    currentchar = val[i];
                    count = 1;
                }
            }

            result.Append(currentchar);
            if (count > 1)
                result.Append(count);

            Console.WriteLine(result);
        }
        public void prime()
        {
            int num = 7;
            if (num <= 1)
            {
                Console.WriteLine("not prime");
            }
            for(int i=2; i< num; i++)
            {
                if (num % i == 0)
                {
                    Console.WriteLine("not prime");
                    return;
                }
            }
            Console.WriteLine("prime");
        }

        public void DistinctUsingLINQ()
        {
            var obj = new List<int>() { 1, 2, 5, 6, 2, 4, 5, 6 };
            //var dis = obj.Distinct();  //IEnumerable object
            var dis = obj.Distinct().ToList(); //LIST
        }

        public void EvenUsingLINQ()
        {
            var obj = new List<int>() { 2, 7, 6, 3, 8, 9, 2, 1 };
            var even = obj.Where(x => x % 2 == 0).ToList().Distinct();
            Console.WriteLine(String.Join(" ", even));
        }

        public void OddNumUsingLINQ()
        {
            var lst = new List<int>() { 2, 4, 6, 8, 3, 2, 1, 7 };
            lst = lst.Where(x => x % 2 != 0).ToList();
            Console.WriteLine(String.Join(" ", lst));
        }

        public void OrderByUsingLINQ()
        {
            var lst = new List<int>() { 2, 4, 6, 7, 8, 9, 0, 4 };
            Console.Write("Order by ascending: ");
            Console.WriteLine(String.Join(" ", lst.OrderBy(x => x)));

            Console.Write("Order by Descending: ");
            Console.WriteLine(String.Join(" ", lst.OrderByDescending(X => X)));
        }

        public void FirstOrFirstDefault()
        {
            var lst = new List<int>() { 2, 4, 6, 7, 8, 9, 0, 4 };
            List<int> lst2 = new List<int>();
            Console.WriteLine(lst.First());

            Console.WriteLine(lst.FirstOrDefault());

            Console.WriteLine(lst2.FirstOrDefault());
            Console.WriteLine(lst2.First()); //throws an exception. System.InvalidOperationException: 'Sequence contains no elements'

        }

        public void LastOrLastDefault()
        {
            var lst = new List<int>() { 2, 4, 6, 7, 8, 9, 0, 4 };
            List<int> lst2 = new List<int>();
            Console.WriteLine(lst.Last());

            Console.WriteLine(lst.LastOrDefault());

            Console.WriteLine(lst2.LastOrDefault());
            Console.WriteLine(lst2.Last()); //throws an exception. System.InvalidOperationException: 'Sequence contains no elements'
            //0 for int, false for bool
        }

        public void LastOrLastDefaultString()
        {
            var lst = new List<string> { "a", "b", "c" };
            List<string> lst2 = new List<string>();
            Console.WriteLine(lst.Last());

            Console.WriteLine(lst.LastOrDefault());

            Console.WriteLine(lst2.LastOrDefault()); //this returns null//   //0 for int, false for bool, null for string
            Console.WriteLine(lst2.Last()); //throws an exception. System.InvalidOperationException: 'Sequence contains no elements'

        }

        //Any Vs All
        public void AnyorAllLinq()
        {
            var Lst = new List<int>() { 2, 4, 6, 8, 10, 0 };
            var Lst2 = new List<int>() { 1, 3, 5 };
            Console.WriteLine("Even:" + Lst.Any(x => x % 2 == 0));
            Console.WriteLine("Even" + Lst2.Any(x => x % 2 == 0));

            Console.WriteLine("Even:" + Lst.All(x => x % 2 == 0));
            Console.WriteLine("Even" + Lst2.All(x => x % 2 == 0));

            Console.WriteLine("Odd:" + Lst.All(x => x % 2 != 0));
            Console.WriteLine("Odd" + Lst2.All(x => x % 2 != 0));

        }

        //Take(3) is use to take first 3 elements
        //Skip(2) is use to skip first 2 elemetns

        //Zip is use for merging two objects
        public void ZipTwoObjects()
        {
            var numbers = new List<int>() { 1, 2, 3 };
            var letters = new List<string>() { "a", "b", "c" };
            var result = numbers.Zip(letters, (num, letters) => $"{num}-{letters}");
            Console.WriteLine(String.Join(" ", result));
        }


        public void QuerySyntax()
        {
            var customers = new Customers[]
            {
                new Customers{id=1, name="Vishal"},
                new Customers{id=2, name="Sanjana"},
                new Customers{id=3, name="Kamlesh"},

            };

            var orders = new Orders[]
            {
                new Orders{CustomerId=1, id=1,ProductName="mobile"},
                new Orders{CustomerId=2, id=2,ProductName="tv"},
                new Orders{CustomerId=3, id=3,ProductName="washingmachine"}

            };

            var result = from customer in customers
                         join order in orders
                         on customer.id equals order.CustomerId
                         select (new { customer.name, order.ProductName });

            //select ($"{customer.name} bought {order.ProductName}");
            foreach (var obj in result)
            {
                Console.WriteLine($"{obj.name} bought {obj.ProductName}");
            }
            Console.ReadLine();
        }


        public void MethodSyntax()
        {
            var customers = new Customers[]
            {
                new Customers{id=1, name="Vishal"},
                new Customers{id=2, name="Sanjana"},
                new Customers{id=3, name="Kamlesh"},

            };

            var orders = new Orders[]
            {
                new Orders{CustomerId=1, id=1,ProductName="mobile"},
                new Orders{CustomerId=2, id=2,ProductName="tv"},
                new Orders{CustomerId=3, id=3,ProductName="washingmachine"}

            };

            var result = customers.Join(
                orders, //collection to join with
                c => c.id, //key from left table
                o => o.CustomerId,// key from right table
                (c, o) => new { o.ProductName, c.name } //result selector
                );

            //select ($"{customer.name} bought {order.ProductName}");
            foreach (var obj in result)
            {
                Console.WriteLine($"{obj.name} bought {obj.ProductName}");
            }
            Console.ReadLine();
        }

        public void MethodSyntaxMultipleJoin()
        {
            var customers = new Customers[]
            {
                new Customers{id=1, name="Vishal"},
                new Customers{id=2, name="Sanjana"},
                new Customers{id=3, name="Kamlesh"},

            };

            var orders = new Orders[]
            {
                new Orders{CustomerId=1, id=1,ProductName="mobile"},
                new Orders{CustomerId=2, id=2,ProductName="tv"},
                new Orders{CustomerId=3, id=3,ProductName="washingmachine"}

            };

            var payments = new[]
            {
                new { Id = 1, OrderId = 1, Amount = 20000 },
                new { Id = 2, OrderId = 2, Amount = 30000 },
                new { Id = 3, OrderId = 3, Amount = 15000 }
            };

            //var result = customers.Join(
            //    orders, //collection to join with
            //    c => c.id, //key from left table
            //    o => o.CustomerId,// key from right table
            //    (c, o) => new { o.ProductName, c.name } //result selector
            //    );

            var result = customers.Join(
                orders,
                c => c.id,
                o => o.id,
                (c, o) => new { c, o }
                ).Join(
                payments,
                co => co.o.id,
                p => p.Id,
                (co, p) => new { co.o.id, co.o.ProductName, p.Amount }
                );

            //select ($"{customer.name} bought {order.ProductName}");
            foreach (var obj in result)
            {
                Console.WriteLine($"{obj.Amount} bought {obj.ProductName}");
            }
            Console.ReadLine();
        }


        //    var result = customers
        //.Where(c => c.id > 1)                // filter customers first
        //.Join(
        //    orders,
        //    c => c.id,
        //    o => o.CustomerId,
        //    (c, o) => new { c.name, o.ProductName }
        //);
        //in case of method syntax we need to use where first. we need to filter list first then join.


        public void MissingNumber()
        {
            int[] num = { 1, 2, 4, 5, 6, 7, 8, 9 };
            int n = num.Length + 1;
            int expectedsum = n * (n + 1) / 2;
            int actualsum = 0;
            foreach (int number in num)
            {
                actualsum += number;
            }

            Console.WriteLine(expectedsum - actualsum);
        }

        public void findDuplicate()
        {
            string name = "thisisnotfare";
            Dictionary<char, int> dict = new Dictionary<char, int>();
            List<char> lst = new List<char>();
            foreach (char c in name)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]++;
                    if (dict[c] == 2)
                    {
                        lst.Add(c);
                    }
                }
                else
                {
                    dict[c] = 1;

                }
            }

            Console.WriteLine(String.Join(" ", lst));

        }

        public void longestword()
        {
            string input = "This is longest word";
            string longestword = "";
            string curentword = "";
            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];
                if (ch != ' ')
                {
                    curentword += ch;
                }
                else
                {
                    if (curentword.Length > longestword.Length)
                    {
                        longestword = curentword;
                    }
                    curentword = "";
                }
            }

            if (curentword.Length > longestword.Length)
            {
                longestword = curentword;
            }
        }


        public void RearrangeArray(int[] arr)
        {
            int[] num = { 1, 2, 4, 0, 8, 6, 0, 4 };

            int pos = 0;

            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] != 0)
                {
                    arr[pos] = num[i];
                    pos++;
                }
            }

            while (pos < arr.Length)
            {
                arr[pos] = 0;
                pos++;
            }
        }
        public void FindFreqUsingAscci()
        {
            int[] freq = new int[256];
            string name = "thisisnotfare";
            foreach (char c in name)
            {
                freq[c]++;
            }

            for (int i = 0; i < freq.Length; i++)
            {
                if (freq[i] > 0)
                {
                    Console.WriteLine($"{(char)i}:{freq[i]}");
                }
            }

            Console.WriteLine("------------------");
        }

        public void test()
        {
            int[] arr = { 2, 4, 6, 7, 3, 2, 1, 99 };

            int maxsum = int.MinValue;
            for (int i = 0; i < arr.Length - 2; i++)
            {
                int currentsum = arr[i] + arr[i + 1] + arr[i + 2];
                if (currentsum > maxsum)
                {
                    maxsum = currentsum;
                }
            }

            Console.WriteLine("Maxsum is:" + maxsum);
        }

        public void removedupliacte()
        {
            string val = "abcdefgh";
            string str = "";
            foreach (char c in val)
            {
                if (!str.Contains(c)) {
                    str += c;
                }
            }

            Console.WriteLine(str);
        }
        public void findfrequencyUsingDict()
        {
            string name = "thisisnotfare";
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char c in name)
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
            foreach (var value in dict)
            {
                Console.WriteLine($"{value.Key}:{value.Value}");
            }
        }


        public void reversewords()
        {
            string input = "reverse this words";
            string[] splitarray = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Array.Reverse(splitarray);
            Console.WriteLine(String.Join(" ", splitarray));
        }

        //public void manualreversewords


    }
}
