using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int A = int.Parse(input[0]);
        int B = int.Parse(input[1]);
        int X = int.Parse(input[2]);
        int Y = int.Parse(input[3]);

        Console.WriteLine(A*X+B*Y);
    }
}