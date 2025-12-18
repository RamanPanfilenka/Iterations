namespace Iterations
{
    internal class Breack
    {
        public void RunExample() 
        {
            do
            {
                Console.WriteLine("Enter Q to exit from the do:");
                var input = Console.ReadLine();
                if (input == "Q")
                    break;
            } while (true);

            while (true)
            {
                Console.WriteLine("Enter Q to exit from the while:");
                var input = Console.ReadLine();
                if (input == "Q")
                    break;
            }

            for (; ; )
            {
                Console.WriteLine("Enter Q to exit from the for:");
                var input = Console.ReadLine();
                if (input == "Q")
                    break;
            }

            int[] array = [1, 2, -3, 4, -5];

            foreach (var number in array)
            {
                Console.WriteLine(number);

                if (number < 0)
                    break;
            }


            for (; ; )
            {
                Console.WriteLine("Enter Q to exit from the for1:");
                var input = Console.ReadLine();
                if (input == "Q")
                    break;
                for (; ; )
                {
                    Console.WriteLine("Enter Q to exit from the for2:");
                    var input2 = Console.ReadLine();
                    if (input2 == "Q")
                        break;
                }
            }
        }
    }
}
