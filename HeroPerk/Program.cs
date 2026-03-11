using System;

namespace HeroPerk
{
    public class Program
    {
        private static void Main(string[] args)
        {
            //Console.WriteLine("Hello LP!");
            //string w, a, s, d;

        Perks doublePerk = Perks.DoubleJump;
        doublePerk &= ~Perks.DoubleJump;

        
    foreach(char i in args[0])
    {
        if(i == 'w')
        {
            Console.Write(Perks.WarpShift);
        continue;
        }
        if(i == 'a')
        {
            Console.Write(Perks.Stealth);
        continue;
        }
        if(i == 'd')
        {
            Console.Write(Perks.DoubleJump);
            //if (i.Length )
        continue;
        }
        if(i == 's')
        {
            Console.Write(Perks.AutoHeal);
        else
            {    
            Console.WriteLine("!Not gonna make it!");
            }
        continue;
        }
        else
        {
            Console.WriteLine("!No perks at all!");
        }

        if ((doublePerk & Perks.Stealth) == Perks.Stealth)
            Console.WriteLine("!Silent Jumper!");

        

        
        

    }




//switch (question)

        }
    }
}
