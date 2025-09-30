namespace Assignment6._2._1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Stack stack = new Stack(5);

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Print();

            Console.WriteLine($"Popped: {stack.Pop()}");
            stack.Print();
        }
    }
}
