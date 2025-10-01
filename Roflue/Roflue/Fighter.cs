using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;

namespace Roflue
{
    internal class Fighter : Entity
    {
        public Fighter(int id, string name, Vector2 pos, Vector2 scale, entityType entityType, ElementType elementType) : base(id, name, pos, scale, entityType) 
        {
            Skills = new List<Skill>();
           
            SkillManager = new SkillManager();
            SkillManager.AddNewSkill(this, Skills[0], 0);
            _type = elementType;
            IsDead = false;
        }

        protected StatsManager Statistiques { get; set; }
        public StatsManager StatsManager { get; private set; }
        public SkillManager SkillManager { get; private set; }

        public List<Skill> Skills { get; set; }
        public bool IsDead { get; set; }
        
        public ElementType _type;

        public void UseSkill(int id, Fighter target)
        {
            SkillManager.UseSkill(this, target, id);
        }
    }
}
