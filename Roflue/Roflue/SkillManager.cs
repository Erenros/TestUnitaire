using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;

namespace Roflue
{
    internal class SkillManager
    {
        public SkillManager() 
        {
            AllSkills = new List<Skill>();
            AllSkills.Add(fireBall);
        }

        public List<Skill> AllSkills { get; set; }

        Skill fireBall = new Skill("fireball", "Fireball inflict damage", 10, 100, 10, Skill.AuthorizedFighter.PLAYER);
        Skill heal = new Skill("heal", "Heal regain health", 5, 100, 10, Skill.AuthorizedFighter.PLAYER);
        

        public void LearnNewSkill(Fighter fighter, int index)
        {
            //if (fighter.ListLearnedSkill[index] != null)
            //    DeleteSkill(fighter, index);

            if (fighter.EntityType == entityType.PLAYER && AllSkills[index].ActualAuthorizedFighter == Skill.AuthorizedFighter.ENNEMI) return;
            if (fighter.EntityType == entityType.ENNEMI && AllSkills[index].ActualAuthorizedFighter == Skill.AuthorizedFighter.PLAYER) return;

            fighter.ListLearnedSkill.Add(AllSkills[index]);
        }

        public void DeleteSkill(Fighter fighter, int index)
        {
            fighter.ListLearnedSkill.RemoveAt(index);
        }

        public void UseSkill(Fighter caster, Fighter target, int index)
        {
            if (caster.StatsManager.GetActualStat(ActualStat.ACTUAL_MANA) < caster.ListLearnedSkill[index].ManaCost)
            {
                Console.WriteLine($"{caster.Name} not enough mana for {caster.ListLearnedSkill[index].Name} !");
                return;
            }

            caster.StatsManager.SetActualStat(ActualStat.ACTUAL_MANA, -caster.ListLearnedSkill[index].ManaCost);

            switch (caster.ListLearnedSkill[index].Name)
            {
                case "Fireball":
                    FireBall(caster, target, index);
                    break;

                case "Heal":
                    Heal(caster, target, index);
                    break;

                default:
                    break;
            }
        }

        private void FireBall(Fighter caster, Fighter target, int index)
        {
            Console.WriteLine($"{caster.Name} cast {caster.ListLearnedSkill[index].Name} on {target.Name} !");
            target.StatsManager.TakeDamage(caster.ListLearnedSkill[index].Power);
            //target.ApplyStatus("Burn");
        }

        private void Heal(Fighter caster, Fighter target, int index)
        {
            Console.WriteLine($"{caster.Name} heal {target.Name} !");
            target.StatsManager.Heal(-caster.ListLearnedSkill[index].Power);
        }
    }
}
