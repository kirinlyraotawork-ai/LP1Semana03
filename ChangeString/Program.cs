using System;
using System.Runtime.CompilerServices;

namespace ChangeString
{
    public class Program
    {
        private static void Main(string[] args)
        {
            string response, answer;
            //char answer;
            //char answer;
            char a = 'x';

            Console.Write("String: ");
            response = Console.ReadLine();
            Console.Write("Caráter: ");
            answer = Console.ReadLine();
            char new_answer = Convert.ToChar(answer);
            foreach (char letter in response){
                if (letter != new_answer)
                {
                    Console.Write(letter);
                    //new_answer.Replace("x");
                }
                else if(letter == new_answer){
                    Console.Write(a);
                continue;
            //response.Replace(char c= "o");
            }
                else
                {
                    break;
                }
        }
    }
}
}
