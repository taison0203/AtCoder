using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        double A = double.Parse(input[0]);
        double B = double.Parse(input[1]);

        double sum = A;
        int count = 1;

        if(A * 2 <= B)
        {
            Console.WriteLine(-1);
            return;
        }

        while(sum < B)
        {
            A /= 2;
            sum += A;
            count++;
        }
        Console.WriteLine(count);
    }
}