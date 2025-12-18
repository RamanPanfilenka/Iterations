namespace Iterations
{
    internal class While
    {
        public void RunExample() 
        {
            NumberEnterDoWhile(false);
            NumberEnterWhile(true);
            NameSearch();
        }

        void NumberEnterDoWhile(bool isNumberInvalid) 
        {
            do 
            {
                Console.WriteLine("Enter the number (> 10):");
                var numberString = Console.ReadLine();
                var number = int.Parse(numberString);

                isNumberInvalid = number <= 10;
            } while (isNumberInvalid);
        }

        void NumberEnterWhile(bool isNumberInvalid)
        {
            while (isNumberInvalid) 
            {
                Console.WriteLine("Enter the number (> 10):");
                var numberString = Console.ReadLine();
                var number = int.Parse(numberString);
                isNumberInvalid = number <= 10;
            }
        }

        void NameSearch() 
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();

            string[] names = ["Raman", "Anton", "Andrey"];

            var index = 0;
            while (names[index] != name)
            {
                index++;
            }

            Console.WriteLine(index);
        }
    }
}
