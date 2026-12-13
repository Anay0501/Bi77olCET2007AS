using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bi77olCET2007AS
{
    public class Mage : Character
    {
        public Mage(string name) : base(name, 15, 3, 0)
        {
        }

        public override string SpecialAbility(Character target)
        {
           
            Health = Math.Min(15, Health + 3); // math.min used to prevent the mage from healing above their max health of 15.
            return "Mage has healed themself.";
        }
    }
}
