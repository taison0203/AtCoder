using System;

class Program
{
    static void Main(string[] args)
    {
        string S = Console.ReadLine();

        int count = 0;

        foreach(char c in S){
            if(c == 'o'){
                count++;
            }
        }

        if(count % 2 == 1){
            Console.WriteLine("odd");
        }
        else {
            Console.WriteLine("even");
        }
    }
}

