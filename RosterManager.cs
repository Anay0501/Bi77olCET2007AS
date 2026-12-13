using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bi77olCET2007AS
{
    public class RosterManager
    {
        // This class is responsible for managing the roster of characters in the game.
        // It will handle character sorting, searching, the Json files and action log.

        public static void SortHealth(List<Character> characters)
        {
            for (int i = 0; i < characters.Count - 1; i++) // .Count adapts to exact number in roster.
            {
                for (int j = 0; j < characters.Count - i - 1; j++) // -i stops sorted names being redone.
                {
                    if (characters[j].Health > characters[j + 1].Health)
                    {
                        Character temp = characters[j]; // temp used values aren't lost.
                        characters[j] = characters[j + 1];
                        characters[j + 1] = temp;
                    }
                }
            }
        }
        public static void SortName(List<Character> characters, string name)
        {
            foreach (Character c in characters)
            {
                if (c.Name == name) ;
            }
        }
    }
}