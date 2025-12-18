namespace Iterations
{
    internal class Continue
    {
        public void RunExample() 
        {
            var number = 0;
            Console.WriteLine("////////////////////////////");
            Console.WriteLine("Do:");
            do
            {
                number++;
                if (number == 5) 
                {
                    continue;
                }

                if (number > 10) 
                {
                    break;
                }

                Console.WriteLine(number);
            } while (true);

            Console.WriteLine("////////////////////////////");
            Console.WriteLine("While:");
            number = 0;
            while (true)
            {
                number++;
                if (number == 5)
                {
                    continue;
                }

                if (number > 10)
                {
                    break;
                }

                Console.WriteLine(number);
            }

            Console.WriteLine("////////////////////////////");
            Console.WriteLine("For:");
            number = 0;
            for (; ; )
            {
                number++;
                if (number == 5)
                {
                    continue;
                }

                if (number > 10)
                {
                    break;
                }

                Console.WriteLine(number);
            }

            Console.WriteLine("////////////////////////////");
            Console.WriteLine("Foreach:");
            int[] array = [1, 2, -3, 4, -5];

            foreach (var element in array)
            {

                if (element < 0)
                    continue;

                Console.WriteLine(element);
            }

            Console.WriteLine("////////////////////////////");
            Console.WriteLine("2 For:");
            int number1 = 0;
            for (; ; )
            {
                var number2 = 0;
                for (; ; )
                {
                    number2++;
                    if (number2 == 5)
                    {
                        continue;
                    }

                    if (number2 > 10)
                    {
                        break;
                    }

                    Console.WriteLine($"For2:{number2}");
                }

                number1++;
                if (number1 == 5)
                {
                    continue;
                }

                if (number1 > 10)
                {
                    break;
                }

                Console.WriteLine($"For1:{number1}");
            }
        }
    }
}
