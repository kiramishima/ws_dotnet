delegate int Transformer(int x);

class Program
{
    static int Square(int x) => x * x;
    
    static void Main()
    {
        Transformer t = Square;
        // is shorthand for:
        // Transformer t = new Transformer (Square);
        int answer = t(3);    // answer is 9
        // is shorthand for
        // t.Invoke(3)
        System.Console.WriteLine(answer); // Output: 25
    }
}