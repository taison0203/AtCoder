using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int N = int.Parse(input[0]);
        int M = int.Parse(input[1]);

        string[] S = new string[N];

        for(int i = 0; i < N; i++)
        {
            S[i] = Console.ReadLine();
        }

        int index = -1;
        for(int i = 0; i < M; i++)
        {
            if(S[0][i] == 'x')
            {
                index = i;
                break;
            }

        }

        if(index != -1 && S[1][index] == 'x')
        {
            Console.WriteLine("Drain" + " " + (index+1));
        }

        int index2 = -1;

        for(int i = 0; i < N; i++)
        {
            if(S[i][0] == 'x')
            {
                index2 = i;
                break;
            }
        }

        if(index2 != -1 && S[index2][1] == 'x')
        {
            Console.WriteLine("Faucet" + " " + (index2+1));
        }
    }
}