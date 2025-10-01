using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Roflue
{
    internal  class Skill
    {
        public enum AuthorizedFighter
        {
            PLAYER,
            ENNEMI
        }
                
        public Skill(string name, string description, int power, int accuracy, int manaCost, AuthorizedFighter authorizedFighter) 
        {
            ActualAuthorizedFighter = authorizedFighter;
        }

        public AuthorizedFighter ActualAuthorizedFighter { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        //public int Level { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public int ManaCost { get; set; }
    }
}
