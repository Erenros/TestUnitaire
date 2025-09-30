using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.EntityManager;

namespace FF7_Temporary
{
    internal class Fighter : Entity
    {
        public Fighter(int id, string name, Vector2 pos, Vector2 scale, entityType entityType, ElementType elementType) : base(id, name, pos, scale, entityType) 
        {
            _skills = new List<Skill>();
           
            _skillManager = new SkillManager();
            _skillManager.AddNewSkill(this, _skills[0], 0);
            _type = elementType;
            _isDead = false;
        }

        protected FighterState _state { get; set; }
        protected StatsManager _statistiques { get; set; }
        public StatsManager _statsManager { get; set; }
        public SkillManager _skillManager { get; set; }

        public List<Skill> _skills { get; set; }
        public bool _isDead { get; set; }
        
        public ElementType _type;

        public void UseSkill(int id, Fighter target)
        {
            _skillManager.UseSkill(this, target, id);
        }

        //public void Die()
        //{
        //    GameManager.GetInstance().OnDead += AddDeath();

        //}

        //public void AddDeath()
        //{
        //    return 1;
        //}
    }
}
