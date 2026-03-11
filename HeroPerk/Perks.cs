using System;

namespace HeroPerk
{
    [Flags]
    public enum Perks
    {
        WarpShift = 1 << 0,
        Stealth = 1 << 1,
        AutoHeal = 1 << 2,
        DoubleJump = 1 << 3
    }

    string w, a, s, d;

    foreach(char i in args[0])
    {
        if (i == w){
        return Console.Write("Warpshift");
        continue;
        }
    }




//switch (question)
}

