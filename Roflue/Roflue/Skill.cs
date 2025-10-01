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
            ENNEMY
        }
                
        public Skill(SkillManager.SkillName name, string description, int power, int accuracy, int manaCost, AuthorizedFighter authorizedFighter, ElementType elemType) 
        {
            ActualAuthorizedFighter = authorizedFighter;
            Name = name;
            Description = description;
            Power = power;
            Accuracy = accuracy;
            ManaCost = manaCost;
            ElemType = elemType;
        }

        public AuthorizedFighter ActualAuthorizedFighter { get; set; }

        public SkillManager.SkillName Name { get; set; }
        public string Description { get; set; }
        //public int Level { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public int ManaCost { get; set; }
        public ElementType ElemType { get; set; }
    }
}
