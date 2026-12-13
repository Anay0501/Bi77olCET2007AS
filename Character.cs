using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bi77olCET2007AS
{
    public abstract class Character
    {
            // these are the properties of the character class and need to be kept private to ensure encapsulation and data integrity. The properties are accessed and modified through public getters and setters.
        private string name;
        private int health;
        private int attack;
        private int defense;
        public abstract string SpecialAbility(Character target); // character target is used over something like npc target so the computer enemy can also inherit from this and reduces repeat code as I am just gonna reuse the subclasses for the computer enemy.

        protected Character(string name, int health, int attack, int defense)
        {
            Name = name;
            Health = health;
            Attack = attack;
            Defense = defense;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                name = value;
            }
        }

        public int Health 
        {
            get { return health; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Health must be more than 0.");
                health = value;
            }
        }

         public int Attack
        {
              get { return attack; }
              set
         {
            if (value < 0)
                throw new ArgumentException("Attack must be more than 0.");
            attack = value;
         }
        }
        public int Defense // the 0 and 1 values are kinda like an on and off switch.
        {
            get { return defense; }
            set
            {
                if (value < 0 || value > 1)
                    throw new ArgumentException("Defense must be between 0 and 1.");
                defense = value;
            }
        }
        public void takeDamage(int incomingDamage)
            {
            int damageDealt;
            if (Defense == 1)
            {
                damageDealt = (int)(incomingDamage * 0.8); // Reduce damage by 20% if defense is active.
                Defense = 0; // Reset defense after it has been used to reduce damage.
            }
            else
            {
                damageDealt = incomingDamage;
            }

            int newHealth = health - damageDealt; //using newHealth to calculate health to prevent health from going below 0, which would be invalid.
            if (newHealth < 0)
            {
                health = 0;
            }
            else
            {
                health = newHealth;
            }


        }

    }

}
