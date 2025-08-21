using CodeBase.BasicCodes;
using CodeBase.BasicCodes;
using System.Diagnostics;

//delegate is a variable whihc holds the reference of the method or it is the pointer to that method. 
//a delegate can refer to more than one method of same returntype and same parameters.
//we use delegate when we pass method as a parameter.
//Action and func is a built in delegate

//multicast delegates: we can assign more than 1 method to one delegate. it will return output for multiple methods.
//multicast delegate is a delegate that holds the reference of more than 1 method.

//delegate pointing methods without name are called anonymous delegates.
//we assign method without name to delegate called anonymous delegate

//event is notification mechanism that depends on delegate

//Lambda Expression is used to define anonymous function, a function without name;
// x=>{ returns x==5;}

public delegate void Calculator(int x, int y);

public delegate int MultiCalculator(int x, int y);

public delegate void AnonymousDelegate(int x, int y);

public delegate void Nameofdelegate(int x, int y);
public class Practise
{
    public static void Add(int x, int y)
    {
        Console.WriteLine(x+y);
    }

    public static void Mul(int x, int y)
    {
        Console.WriteLine(x * y);
    }

    public static void MultiAdd(int x, int y)
    {
        Console.WriteLine(x + y);
    }

    public static void MultiMul(int x, int y)
    {
        Console.WriteLine(x * y);
    }
    public static void Main()
    {

        //single delegate
        //Calculator calc = new Calculator(Add);

        //calc(10, 39);

        ////multicast delegate
        //Calculator multicalc = MultiAdd;
        //multicalc += MultiMul;

        //multicalc(10, 39);

        ////anonymous delegate
        //AnonymousDelegate AnoDelegate = delegate (int x, int y)
        //{
        //    Console.WriteLine(x + y);
        //};

        //AnoDelegate(5, 5);

        //Lambda Expression is used to define anonymous function, a function without name;
        // x=>{ returns x==5;}

        //List<int> words = new List<int> { 2, 6, 8, 0, 5, 6, 8, 4, 3, 1 };
        //List<int> even = words.FindAll(x => x % 2 == 0);

        //Console.WriteLine(String.Join(" ", even));

        //Nameofdelegate name = Add;
        //name += Mul;

        //name(1, 2);

        BasicCoding bc = new BasicCoding();
        //bc.test();

        PractiseClass pc = new PractiseClass();
        pc.compression();
        //bc.findMissingNumber([1,2,3,5,6,7,8,9]);
        //Console.WriteLine(bc.RemoveDuplicate());
        //Console.WriteLine(bc.Fibonacci());
        //Console.WriteLine(bc.findallpairs());
        //bc.FindPairs(); 
        //abcdabcd
        //bool Isrotation = StaticClass.IsRotation("abcd", "bcda");
        //Console.WriteLine(bc.IsRotation("abcd","bace"));
        //Console.WriteLine(StaticClass.StringCompression("aaabbbcccddddfeeeehhhhj"));
        //bc.RearrangeArray([4,5,8,0,6,32,0,4,1]);
        //int[] arr = bc.FindDuplicateElements();
        //foreach(int a in arr)
        //{
        //    Console.Write("[{0}]", String.Join(", ", arr));
        //}
        //bc.FindDuplicateElements();
    }
   
}

