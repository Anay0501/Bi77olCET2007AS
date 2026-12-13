using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bi77olCET2007AS
{
    public static class CharacterFactory // static class used to allow other code segments better access to it.
    {
        public static Character CreateCharacter(string characterType, string name)
        {
            switch (characterType.ToLower()) // to remove case sensitivity from search function later.
            {
                case "mage":
                    return new Mage(name);
                case "knight":
                    return new Knight(name);
                case "ranger":
                    return new Ranger(name);
                default:
                    throw new ArgumentException("Not a character."); // error message if the user inputs a character that doesn't exist.

            // This also allows for more types to be added using this pattern and makes unit testing easier.
            }
        }
    }
}
