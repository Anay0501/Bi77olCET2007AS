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
                if (value < 0 || value > 20)
                    throw new ArgumentException("Health must be between 0 and 20.");
                health = value;
            }
        }

         public int Attack
        {
              get { return attack; }
              set
         {
            if (value < 0 || value > 5)
                throw new ArgumentException("Attack must be between 0 and 5.");
            attack = value;
         }
        }
        public int Defense
        {
            get { return defense; }
            set
            {
                if (value < 0 || value > 20)
                    throw new ArgumentException("Defense must be between 0 and 20.");
                defense = value;
            }
        }
        public void takeDamage(int damage)
           // check if the character is defending, if so, reduce the damage by half
        {
            int effectiveDamage = damage - Defense;
            if (effectiveDamage < 0)
                effectiveDamage = 0;
            Health -= effectiveDamage;
        }
        public bool IsDefending { get; set; } = false;

    }

}
