namespace Practice
{
    internal class ForLoopExample
    {
        static void Main()
        {
            Console.WriteLine("For Loop Step Increment");
            for (int step = 1; step <=10; step++)
            {
                Console.WriteLine("Step is " + step);
            }
            Console.WriteLine("For Loop Step Decrement");
            for(int step = 10; step >=1; step--)
            {
                Console.WriteLine("Step is " + step);
            }



        }
      

    }
}