using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int N = int.Parse(input[0]);
        int K = int.Parse(input[1]);
        string S = Console.ReadLine();

        int count = 0;

        for (int r = 0; r < K; r++)
        {
            bool flag = false;

            for (int i = r; i < N; i += K)
            {
                if (S[i] == 'o')
                {
                    if (!flag)
                    {
                        count++;
                        flag = true;
                    }
                }
                else
                {
                    flag = false;
                }
            }
        }

        Console.WriteLine(count);
    }
}