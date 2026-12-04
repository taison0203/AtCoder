using System;

class Program
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split();
        int N = int.Parse(input[0]);
        int Q = int.Parse(input[1]);
        int[] K = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        int[] num = new int[N];

        for(int i = 0; i < N; i++)
        {
            num[i] = i+1;
        }

        for(int i = 0; i < Q; i++)
        {
            int tmp = K[i];
            int[] sub = new int[N];

            for(int j = 0; j < K[i]; j++)
            {
                sub[j] = num[tmp-1] * -1;
                tmp--; 
            }

            for(int j = 0; j < N; j++)
            {
                if(j < K[i])
                {
                    num[j] = sub[j];
                }
            }
        }

        for(int i = 0; i < N; i++)
        {
            Console.WriteLine(num[i]);
        }

    }
}