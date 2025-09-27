using System.Collections.Immutable;
using System.ComponentModel.Design;
using System.Transactions;

namespace assigment_session_5_C_
{
    internal class Program
    {
        public static void sharp(String sharp,int number =20){
            for (int i = 0; i < number; i++) { Console.Write(sharp); }

            Console.WriteLine("");
            }
        #region method(Q-1)
        public static void swap01(int x,int y) {
            int test = x;
            x = y;
            y = test;
        
        
        }
        public static void swap01(ref int x, ref int y)
        {
            int test = x;
            x = y;
            y = test;


        }
        #endregion
        #region method(Q-2)
        public static int SumArray(int[] arr)
        {
            int sum = 0;
            if (arr is not null)
            {
                arr = new int[] { 10, 20, 30, 40 };
                for (int i = 0; i < arr.Length; i++)
                    sum += arr[i];
            }
            return sum;
        }
        public static int SumArray(ref int[] arr)
        {
            int sum = 0;
            if (arr is not null)
            {
                arr = new int[] { 10, 20, 30, 40 };
                for (int i = 0; i < arr.Length; i++)
                    sum += arr[i];
            }
            return sum;
        }
        #endregion
        #region method(Q-3)
        public static void sumSub(int x,int y ,out int sum,out int sub) {
        sum = x + y;
            sub = x - y;
        }
        #endregion
        #region method(Q-4)
        public static int sum_of_the_individual_digits(int number) { 
        
        int sum = 0;
            while (number != 0) {
                sum += number % 10;
                number /= 10;
            }
            return sum;

           
        }

        #endregion
        #region method(Q-5)
        public static bool isprime(int number) {
            if (number == 0) return false;
            if (number == 2) return true;
            if (number %2==0) return false;
            if(number==3 ) return true;


            return true;
        }
        #endregion
        #region method(Q-6)
        public static void maxmin(ref int[] arr) {

         arr[0]=   arr.Max();
          arr[1]=  arr.Min();
                
            
        }
        #endregion
        #region method(Q-7)
        public static double factorial(int  number) {
            int result = 1;
            if (number > 0)
            {
               
                for (int i = 1; i <= number; i++)
                {
                    result *= i;
                }

            }
            else { Console.WriteLine("error"); }
            return result;
            
        
        }

        #endregion

        #region method(Q-9)
        public static double sum(int[] arr) {
        int sum = 0;
            for (int i = 0; i < arr.Length; i++) { 
            sum += arr[i];

            
            }
            return sum;
        }
        #endregion


        #region method(Q-11)
        public static double count(int[] arr)
        {
            int count = 0;
          
                count =arr.Length;


            
            return count;
        }


        #endregion
        #region method(Q-13)
        public static int secondmax(int[] arr) {
            Array.Sort(arr);
            Array.Reverse(arr);
            return arr[1];

        }
        #endregion
        static void Main(string[] args)
        {
            #region Q-1
            //int x = 15;
            //int y = 20;
            //Console.WriteLine($"X={x}\n Y={y}");
            //sharp("=",10);
            //swap01(x,y);
            //Console.WriteLine($"X={x}\n Y={y}");
            //// الجزء الاول يوضح انه مع تغير swap بميثود فضلت نتيجه زي ما هي 
            //sharp("-", 25);
            //int u = 15;
            //int r = 20;
            //Console.WriteLine($"X={x}\n Y={y}");
            //sharp("=");
            //swap01(ref u, ref r);
            //Console.WriteLine($"X={u}\n Y={r}");
            ////هنا بيتغير المطلوب في جزء تاني 



            #endregion

            #region Q-2
            //int[] number = new int[6] { 1, 2, 3, 4, 5, 6 };
            //int result =SumArray (number);
            //Console.WriteLine(result);
            //Console.WriteLine(number[0]);
            //sharp("*", 25);

            //int result01 = SumArray(ref number);
            //Console.WriteLine(result);
            //Console.WriteLine(number[0]);
            //// هنا في حالات عادية مفيش فرق ولكن لو كاتب مصفوفه كاملة هتختلف في نتايج مطلوبه



            #endregion


            #region Q-3
            //int b = 20, u = 5;

            //sumSub(b, u, out int sum, out int sub);
            //Console.WriteLine($"sum={sum} and sub ={sub}");


            #endregion

            #region Q-4
            //Console.WriteLine("enter number to sum of the individual digits");
            //int.TryParse(Console.ReadLine(), out int number);
            // int final=sum_of_the_individual_digits(number);
            //Console.WriteLine($"number ={number} sum of the individual digits= {final}");



            #endregion

            #region Q-5
            //Console.WriteLine("enter number is prime");
            //int.TryParse(Console.ReadLine(), out int number);
            //bool result =isprime (number);
            //Console.WriteLine(result);




            #endregion

            #region Q-6
            //int[] arr = new int[] { 2, 1, 2, 4, 5, 6, 7, 8, 9, 10, 11 };
            //maxmin(ref arr);
            //Console.WriteLine($"max number ={arr[0]} and min ={arr[1]}");


            #endregion


            #region Q-7
            //Console.WriteLine("enter number => factorial");
            //int.TryParse(Console.ReadLine(), out int number);
            //int x = (int)factorial(number);
            //Console.WriteLine($"number = {number} factrial = {x}");


            #endregion

            #region Q-8
            // مش عارف عايز ايه 

            #endregion

            #region Q-9
            //int [] arr = { 1, 2, 3, 10, 60, 50, 300, 200,  100 };
            //double sum1 = sum(arr);
            //Console.WriteLine($"sum number array={sum1}");


            #endregion

            #region Q-10
            //int[] arr = { 1, 2, 3, 4, 5 };
            //int [] arr2 = { 7,8,9,10,11};
            //int[] arr3=new int[12];
            //Array.Copy(arr, arr3, 4);
            //Array.Copy(arr2, arr3, 4);
            //Array.Sort(arr3);
            //Console.WriteLine(arr3);
            //// مش عايز يطلع output 

            #endregion

            #region Q-11
            //int[] num = { 1, 2, 3,20,30,70,180,90 };
            //double result =count (num);
            //Console.WriteLine(result);


            #endregion

            #region Q-12

            //int[]number = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //Console.WriteLine($"max number on array ={number.Max()}\nmin number on array ={number.Min()}  ");

            #endregion

            #region Q-13
            //int[] num = { 1, 2, 3, 20, 30, 70, 180, 90 };
            //int result =secondmax(num);
            //Console.WriteLine($"second max number ={result}");

            #endregion


            #region Q-14
            //Console.WriteLine("enter number elenment array ");
            //int.TryParse(Console.ReadLine(), out int num);
            //int[] arr = new int[num];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine($"enter elenment number {i + 1}");
            //    int.TryParse(Console.ReadLine(), out int num1);
            //    arr[i] = num1;


            //}
            //sharp("=", 30);
            //for (int i = 0; i < arr.Length; i++) { Console.WriteLine($"number for element {i + 1}={arr[i]}"); }
            //sharp("=", 30);

            //int first =Array.IndexOf(arr, 7); int end =Array.LastIndexOf(arr,7);
            //Console.WriteLine($"the longest distance is between(7) = \n end={end}-first={first}\n result ={end-first} ");
            #endregion

            #region Q-15
            //String[] strings = {"this", "is  ","a", "test" };
            //Array.Reverse (strings);
            //for (int i = 0; i < strings.Length; i++)
            //{
            //    Console.Write ($"  {strings[i]}");
            //}
            //Console.WriteLine("");
            //String[] strings1 = { "all", "your  ", "base" };
            //Array.Reverse(strings1);
            //for (int i = 0; i < strings1.Length; i++)
            //{
            //    Console.Write($"  {strings1[i]}");
            //}
            //Console.WriteLine("");
            //String[] strings2 = { "word", "hello" };
            //Array.Reverse (strings2);
            //for (int i = 0; i < strings2.Length; i++)
            //{
            //    Console.Write($"  {strings2[i]}");
            //}


            #endregion
            #region Q-16
            //int[,] Marks = new int[2, 5] ;
            //for (int i = 0; i < Marks.GetLength(0); i++)
            //{
            //    Console.WriteLine($"The Grades Of student Number {i + 1}");
            //    for (int k = 0; k < Marks.GetLength(1); /*k++*/)
            //    {
            //        Console.Write($"Subject Number marks {k + 1} : ");
            //        bool Flag = int.TryParse(Console.ReadLine(), out Marks[i, k]);
            //        if (Flag)
            //            ++k;
            //    }
            //}
            //int[,] Marks2 = new int[2, 5];
            //Array.Copy(Marks,Marks2,10);
            //for (int i = 0; i < Marks2.GetLength(0); i++)
            //{
            //    Console.WriteLine($"The Grades Of student Number mark2 {i + 1}");
            //    for (int k = 0; k < Marks2.GetLength(1); )
            //    {
            //        Console.WriteLine($"Subject Number: {Marks2[i,k]} ");


            //            ++k;
            //    }
            //}

            #endregion
            #region Q-17
            //Console.WriteLine("enter number elenment array ");
            //int.TryParse(Console.ReadLine(), out int num);
            //int[] arr = new int[num];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine($"enter elenment number {i + 1}");
            //    int.TryParse(Console.ReadLine(), out int num1);
            //    arr[i] = num1;


            //}
          
            //sharp("=", 30);
            //Array.Reverse (arr);
            //for (int i = 0; i < arr.Length; i++) { Console.WriteLine($"number for element {i + 1}={arr[i]}"); }
            //sharp("=", 30);


            #endregion


        }
    }
}
