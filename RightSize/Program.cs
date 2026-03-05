using System;

namespace RightSize
{
    public class Program
    {
        private static void Main(string[] args)
        {
            /*
            for (int i = 0; i < args.Length; i++)
            {
                Console.WriteLine(args[i]);
            }
            */
            foreach (string s in args)
            {
                if (s.Length <4 ) {
                continue;
                }
                else if (s.Length < 9 ) {
                Console.WriteLine(s);
                continue;
                }
                else
                {
                    Console.WriteLine("EARLY STOP");
                    break;
                }
        }
    }
}
}
