using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bi77olCET2007AS
{
    public class Knight : Character
    {
        public Knight(string name) : base(name, 25, 5, 0)
        {
        }

        public override string SpecialAbility(Character target)
        {
            target.takeDamage(8);
            return "Knight has used their shield to deal 8 damage to the enemy."; // This is less complicated to code than mage as it doesn't need to check other stats.
        }
    }
}
