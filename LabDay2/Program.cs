namespace LabDay2
{
    internal class Program
    {
        static void Main(string[] args)
        //{
        //    Console.Write("Enter score: ");
        //    int score = Convert.ToInt32(Console.ReadLine());

        //    ExamScore(score);
        //}

        //internal static void ExamScore(int score)
        //{      
        //        if (score < 0 || score > 100)
        //        {
        //            Console.WriteLine("score must be between 0 and 100");
        //        }
        //        else if (score > 90)
        //        {
        //            Console.WriteLine("A");
        //        }
        //        else if (score > 80)
        //        {
        //            Console.WriteLine("B");
        //        }
        //        else if (score > 70)
        //        {
        //            Console.WriteLine("C");
        //        }
        //        else if (score > 60)
        //        {
        //            Console.WriteLine("D");
        //        }
        //        else if (score > 50)
        //        {
        //            Console.WriteLine("E");
        //        }
        //        else
        //        {
        //            Console.WriteLine("F");
        //        }           

        //}


        //-----------------------------------------------------------------------------------------------------

        //{
        //    Console.Write("Enter number: ");
        //    int number = Convert.ToInt32(Console.ReadLine());

        //    Sign(number);
        //    OddOrEven(number);
        //    DivisibleBy15(number);
        //}


        //internal static void Sign(int number)
        //{
        //    if (number >= 0)
        //    {
        //        Console.WriteLine("positive");
        //    }
        //    else
        //    {
        //        Console.WriteLine("negative");
        //    }
        //}

        //internal static void OddOrEven(int number)
        //{
        //    if (number % 2 == 0)
        //    {
        //        Console.WriteLine("Even");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Odd");
        //    }
        //}

        //internal static void DivisibleBy15(int number)
        //{
        //    if (number % 15 == 0)
        //    {
        //        Console.WriteLine("Yes");
        //    }
        //    else
        //    {
        //        Console.WriteLine("No");
        //    }
        //}


        //-------------------------------------------------------------------------------------------------


        //{
        //    Console.Write("Enter number 1: ");
        //    int num1 = Convert.ToInt32(Console.ReadLine());
        //    Console.Write("Enter number 2: ");
        //    int num2 = Convert.ToInt32(Console.ReadLine());
        //    Console.Write("Enter number 3: ");
        //    int num3 = Convert.ToInt32(Console.ReadLine());

        //    int[] numbers = [num1, num2, num3];

        //    Console.WriteLine($"Maximum: {Max(numbers)}");




        //}

        //internal static int Max(int[] numbers)
        //{
        //    int max = numbers[0];

        //    for (int i = 1; i < numbers.Length; i++)
        //    {
        //        if (numbers[i] > max)
        //            max = numbers[i];
        //    }

        //    return max;
        //}

        //----------------------------------------

        //{
        //Console.Write("Enter number 1: ");
        //int num1 = Convert.ToInt32(Console.ReadLine());
        //Console.Write("Enter number 2: ");
        //int num2 = Convert.ToInt32(Console.ReadLine());
        //Console.Write("Enter number 3: ");
        //int num3 = Convert.ToInt32(Console.ReadLine());

        //int[] numbers = [num1, num2, num3];

        //Max(numbers);
        //}

        //internal static void Max(int[] numbers)
        //{
        //    int max = numbers[0];

        //    for (int i = 1; i < numbers.Length; i++)
        //    {
        //        if (numbers[i] > max)
        //            max = numbers[i];
        //    }

        //    Console.WriteLine(max);
        //}


        //---------------------------------------------------------


        //{
        //    decimal balance = 1000;

        //    Console.WriteLine("1 - Balansa bax");
        //    Console.WriteLine("2 - Pul elave et");
        //    Console.WriteLine("3 - Pul cixar");
        //    Console.WriteLine("4 - Proqramdan cix");

        //    Console.Write("Emeliyyati secin ");
        //    int secim = Convert.ToInt32(Console.ReadLine());

        //    switch (secim)
        //    {
        //        case 1:
        //            Console.WriteLine($"Balans: {balance}");
        //            break;

        //        case 2:
        //            Console.WriteLine($"Meblegi daxil edin: ");
        //            decimal elaveMebleg = Convert.ToDecimal(Console.ReadLine());
        //            decimal cariBalans = balance + elaveMebleg;
        //            Console.WriteLine($"Balans: {cariBalans}");
        //            break;

        //        case 3:
        //            Console.WriteLine($"Meblegi daxil edin: ");
        //            decimal cixarilanMebleg = Convert.ToDecimal(Console.ReadLine());
        //            decimal qaliqBalans = balance - cixarilanMebleg;

        //            if (cixarilanMebleg > balance)
        //            {
        //                Console.WriteLine($"Balansiniz kifayet qeder deyil");
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Pulunuzu goturun");
        //                Console.WriteLine($"Balans: {qaliqBalans}");
        //            }    
        //            break;

        //        case 4:
        //            Console.WriteLine($"Kartinizi goturun");
        //            break;

        //        default:
        //            Console.WriteLine($"Yanlis secim edilib");
        //            break;
        //    }
        //}


        //----------------------------------------------------------------------


        //{
        //    Console.Write("Enter number: ");
        //    int N = Convert.ToInt32(Console.ReadLine());

        //    int sum = 0;
        //    int oddSum = 0;
        //    int evenCount = 0;

        //    for (int i = 1; i <= N; i++)
        //    {                
        //        Console.WriteLine(i);
        //        sum += i;  

        //        if (i % 2 == 0)
        //        {
        //            evenCount++;
        //        }
        //        else
        //        {
        //            oddSum += i;
        //        }
        //    }

        //    Console.WriteLine($"Sum: {sum}");
        //    Console.WriteLine($"Even count: {evenCount}");
        //    Console.WriteLine($"Odd sum: {oddSum}");

        //}

        //---------------------------------------------------------------------

        //{
        //    int secretNumber = 42;
        //    int guessCount = 0;

        //    Console.Write("Guess the number: ");
        //    int usersGuess = Convert.ToInt32(Console.ReadLine());

        //    while (usersGuess != secretNumber)
        //    {
        //        guessCount++;

        //        if (usersGuess > secretNumber)
        //        {
        //            Console.WriteLine("Enter lower number");

        //        }

        //        else if (usersGuess < secretNumber)
        //        {
        //            Console.WriteLine("Enter higher number");

        //        }

        //        Console.Write("Guess again: ");
        //        usersGuess = Convert.ToInt32(Console.ReadLine());
        //    }
        //    guessCount++;

        //    Console.WriteLine($"Congrats. You guessed correcty in {guessCount} tries.");

        //}



        //-----------------------------------------------------------------------



        {
            Console.Write("What should be the length of array: ");
            int length = Convert.ToInt32(Console.ReadLine());

            int[] nums = new int[length];

            for (int i = 0; i < length; i++)
            {
                Console.Write("Enter number: ");
                nums[i] = Convert.ToInt32(Console.ReadLine());
            }

            int sum = 0;
            double average = 0;

            foreach (int num in nums)
            {
                Console.WriteLine(num);
                sum += num;

            }
            average = ((double)sum / length);

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average}");


            int max = nums[0];
            int min = nums[0];

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > max)
                    max = nums[i];

                if (nums[i] < min)
                    min = nums[i];
            }
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
        }




    }
}
