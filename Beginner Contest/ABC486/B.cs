using System;

class Program
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int N = int.Parse(input[0]);
        int M = int.Parse(input[1]);

        int[] A = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
        Array.Sort(A);

        List<int> list = new List<int>();

        for(int i = 0; i < N; i++)
        {
            list.Add(A[i]);
        }

        int[] X = new int[M];
        int[] Y = new int[M];

        for(int i = 0; i < M; i++)
        {
            string[] xy = Console.ReadLine().Split();
            X[i] = int.Parse(xy[0]);
            Y[i] = int.Parse(xy[1]);
        }

        for(int i = 0; i < M; i++)
        {
            list.Remove(X[i]);
            list.Add(Y[i]);
        }

        list.Sort();

        foreach(int num in list)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}