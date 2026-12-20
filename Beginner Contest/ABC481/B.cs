using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int N = int.Parse(input[0]);
        int K = int.Parse(input[1]);
        int[] A = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        int count = 0;

        for(int i = 0; i < N; i++)
        {
            if(A[i] == K)
            {
                count++;
            }
        }

        for(int i = 0; i < N-1; i++)
        {
            if(A[i] < K && K < A[i+1] || A[i] > K && K > A[i + 1])
            {
                count++;
            }
        }
        Console.WriteLine(count);
    }
}