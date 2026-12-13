using System;

class Program
{
    static void Main(string[] args)
    {
        string[] S = new string[5];

        for(int i = 0; i < 5; i++){
            S[i] = Console.ReadLine();
        }

        int answer = 100;

        int[] rawCount = new int[5];
        int[] colCount = new int[5];

        for(int i = 0; i < 5; i++){
            for(int j = 0; j < 5; j++){
                if(S[i][j] == '.'){
                    rawCount[i]++;
                }
                if(S[j][i] == '.'){
                    colCount[i]++;
                }
            }
        }

        int diaCount = 0;
        int diaCount2 = 0;

        for(int i = 0; i < 5; i++){
            if(S[i][i] == '.'){
                diaCount++;
            }
            if(S[i][S.Length-(i+1)] == '.'){
                diaCount2++;
            }
        }

        for(int i = 0; i < 5; i++){
            answer = Math.Min(answer, rawCount[i]);
            answer = Math.Min(answer, colCount[i]);
        }

        answer = Math.Min(answer, diaCount);
        answer = Math.Min(answer, diaCount2);

        Console.WriteLine(answer);
    }
}

