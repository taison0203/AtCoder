using System;

class Program
{
    static void Main()
    {
        int N = int.Parse(Console.ReadLine());
        string S = Console.ReadLine();

        string A = "Alpha";
        string B = "Bravo";
        string C = "Charlie";

        foreach(char c in S)
        {
            if(c == 'A')
            {
                Console.Write(A + " ");
            }
            else if(c == 'B')
            {
                Console.Write(B + " ");
            }
            else
            {
                Console.Write(C + " ");
            }
        }
        Console.WriteLine();
    }
}