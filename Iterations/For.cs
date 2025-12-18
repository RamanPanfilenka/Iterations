namespace Iterations
{
    internal class For
    {
        void RunExample() 
        {
            string[] names = ["Raman", "Anton", "Andrey"];
            var i = 0;
            for (; ; )
            {
                Console.WriteLine(names[0]);
                i++;
            }

            Console.WriteLine("End");

            void DoSomethingAfter()
            {
                Console.WriteLine("After iteration");
            }
        }
    }
}
