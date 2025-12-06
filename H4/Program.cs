namespace H4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter min: ");
            int min = int.Parse(Console.ReadLine());
            Console.Write("Enter max: ");
            int max = int.Parse(Console.ReadLine());
            if (min > max)
            {
                Console.WriteLine("Min can't be more than max");
                return;
            }
            Console.Write("Enter how many numbers to output: ");
            int count = int.Parse(Console.ReadLine());
            Counter counter = new Counter(min, max);
            Console.WriteLine("\nResult:\n");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(counter.GetValue());
                counter.Increase();
            }

            Console.ReadKey();
        }
    }
}
