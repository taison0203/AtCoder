using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int B = int.Parse(input[0]);
        int R = int.Parse(input[1]);

        int answer = (30-B)*(30-R);

        Console.WriteLine(answer);
    }
}