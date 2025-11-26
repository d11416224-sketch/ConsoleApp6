namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 40;
            int b = 60;
            int Add(int x, int y)
            {
                Console.WriteLine("a= "+a);
                Console.WriteLine("b= "+ b);
                return x + y;
            }
            
            Console.WriteLine(Add(3,4));
            Console.ReadLine();
        }
    }
}
