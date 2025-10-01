using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;

namespace Roflue
{
    internal class Fighter : Entity
    {

        public List<Skill> ListLearnedSkill { get; set; }
        public SkillManager SkilManager { get; set; }

        public Fighter(int id, string name, Vector2 pos, Vector2 scale, entityType entityType, ElementType elementType) : base(id, name, pos, scale, entityType) 
        {
            ListLearnedSkill = new List<Skill>();

            SkilManager = new SkillManager();
            StatsManager = new StatsManager(entityType);
            SkilManager.LearnNewSkill(this, 0);
            _elemType = elementType;
            IsDead = false;
        }

        public StatsManager StatsManager { get; private set; }
        public SkillManager SkillManager { get; private set; }

        public bool IsDead { get; set; }
        
        public ElementType _elemType;

        public void UseSkill(int id, Fighter target)
        {
            SkillManager.UseSkill(this, target, id);
        }
    }
}
