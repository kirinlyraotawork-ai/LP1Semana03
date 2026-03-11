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
            doublePerk ^= Perks.WarpShift;
        continue;
        }
        if(i == 'a')
        {
            doublePerk ^=Perks.Stealth;
        continue;
        }
        if(i == 'd')
        {
            doublePerk ^=Perks.DoubleJump;
            //if (i.Length )
        continue;
        }
        if(i == 's')
        {
            doublePerk ^=Perks.AutoHeal;
        continue;
        }
        else
        {
            Console.WriteLine("!No perks at all!");
        }
    }


        Console.WriteLine(doublePerk);

        if ((doublePerk & Perks.Stealth) == Perks.Stealth && ((doublePerk & Perks.DoubleJump) == Perks.DoubleJump))
        {
                    
               Console.WriteLine("!Silent Jumper!");
        }
        
        if ((doublePerk & Perks.AutoHeal)!= Perks.AutoHeal)
                {
                    Console.WriteLine("!Not gonna make it!");
                
                }



//switch (question)

        }
    }
}
