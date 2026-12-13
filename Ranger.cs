using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bi77olCET2007AS
{
    public class Ranger : Character
    {
        public Ranger(string name) : base(name, 20, 4, 0)
        {
        }

        public override string SpecialAbility(Character target) // is basically the same as Knights ability. so I copied it and changed the damage and text.
        {
            target.takeDamage(8);
            return "Ranger has used their bow to deal 8 damage to the enemy.";
        }
    }
}
