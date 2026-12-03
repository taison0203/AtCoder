using System;

class Program
{
    static void Main()
    {
       int K = int.Parse(Console.ReadLine());
       int[] A = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

       Array.Sort(A);

       bool existNine = false;

       for(int i = 0; i < K; i++)
        {
            if(A[i] == 9)
            {
                existNine = true;
            }
        }

        if (existNine)
        {
            Console.WriteLine(A[0]);
        }
        else
        {
            Console.WriteLine(-1);
        }
    }
}