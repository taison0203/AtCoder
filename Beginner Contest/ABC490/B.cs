using System;

class Program
{
    static void Main()
    {
        int N = int.Parse(Console.ReadLine());
        int[] A = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
        int[] B = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        int answer = 0;

        for(int shift = 0; shift < N; shift++)
        {
            int count = 0;

            for(int i = 0; i < N; i++)
            {
                if(A[i] == B[(i+shift) % N])
                {
                    count++;
                }
            }
            answer = Math.Max(answer, count);
        }
        Console.WriteLine(answer);
    }
}