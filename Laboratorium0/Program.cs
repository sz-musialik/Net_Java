namespace Laboratorium0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            FizzBuzz liczby = new();

            liczby.printResult();
        }
    }

    public class FizzBuzz
    {
        int number_range = 0;

        public FizzBuzz() {
            Console.WriteLine("Podaj ilosc liczb");
            number_range = Convert.ToInt32(Console.ReadLine());
        }

        public void printResult() {
            for (int i = 0; i < number_range; i++)
            {
                if (i % 3 == 0)
                {
                    Console.Write("Fizz");
                }

                if (i % 5 == 0)
                {
                    Console.Write("Buzz");
                }

                if (i % 3 != 0 && i % 5 != 0)
                {
                    Console.Write(i);
                }

                Console.Write("\n");
            }
        }
    }
}
