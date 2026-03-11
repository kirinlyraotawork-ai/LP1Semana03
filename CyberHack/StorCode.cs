using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static CyberHack.SystemType;
using static CyberHack.HackTool;

namespace CyberHack
{
    public class StorCode
    {
        string systemTypeInput;
        string hackToolInput;
        string[] hackToolStrings;

        public StorCode()
        {
            systemTypeInput = Console.ReadLine();
            hackToolInput = Console.ReadLine();
            hackToolStrings = hackToolInput.Split(' ');
            
            SystemType systemType = (SystemType)Enum.Parse(typeof(SystemType), systemTypeInput);
            // Parse systemTypeInput as SystemType

            // for each string in hackToolString parse as HackTool, save in new array

            // verificar se cada hack existe no array de hacks de input, ex:
            // bool hasBackdoor = [NOME DE ARRAY AQUI].Contains(HackTool.Backdoor)

            // ou switch ou 4 (para cada um dos system types) ifs com as condiçoes do slide, eg: if(hasBackDoor && etc..)
            // se if true "System Hacked" else "System Secured"
        }
    }
}