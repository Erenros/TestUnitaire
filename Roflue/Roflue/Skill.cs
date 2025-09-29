using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FF7_Temporary
{
    internal abstract class Skill
    {
        public enum AuthorizedFighter
        {
            PLAYER,
            ENNEMI
        }
                
        public Skill(AuthorizedFighter authorizedFighter) 
        {
            ActualAuthorizedFighter = authorizedFighter;
        }

        required public AuthorizedFighter ActualAuthorizedFighter { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        //public int Level { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public int Crit { get; set; }
        public int ManaCost { get; set; }
    }
}
