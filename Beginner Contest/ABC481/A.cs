using System;

class Program
{
    static void Main(string[] args)
    {
        string[] input = Console.ReadLine().Split();
        int A = int.Parse(input[0]);
        int B = int.Parse(input[1]);

        if(A+B > 9){
            Console.WriteLine("2");
        } 
        else {
            Console.WriteLine("1");
        }
    }
}
