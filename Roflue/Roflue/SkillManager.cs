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

        }

        public void AddNewSkill(Fighter fighter, Skill skill, int index)
        {
            if (index < 0 || index > 3) throw new ArgumentOutOfRangeException("Fighter have only 4 skills", nameof(index));

            if (fighter.EntityType == entityType.PLAYER && skill.ActualAuthorizedFighter == Skill.AuthorizedFighter.PLAYER)
            {
                DeleteSkill(fighter, index);
                fighter.Skills.Insert(index, skill);
            }
        }

        public void DeleteSkill(Fighter fighter, int index)
        {
            fighter.Skills.RemoveAt(index);
        }

        public void UseSkill(Fighter caster, Fighter target, int index)
        {
            if (caster.StatsManager.GetActualStat(ActualStat.ACTUAL_MANA) < caster.Skills[index].ManaCost)
            {
                Console.WriteLine($"{caster.Name} not enough mana for {caster.Skills[index].Name} !");
                return;
            }

            caster.StatsManager.SetActualStat(ActualStat.ACTUAL_MANA, -caster.Skills[index].ManaCost);

            switch (caster.Skills[index].Name)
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
            Console.WriteLine($"{caster.Name} cast {caster.Skills[index].Name} on {target.Name} !");
            target.StatsManager.TakeDamage(caster.Skills[index].Power);
            //target.ApplyStatus("Burn");
        }

        private void Heal(Fighter caster, Fighter target, int index)
        {
            Console.WriteLine($"{caster.Name} heal {target.Name} !");
            target.StatsManager.Heal(-caster.Skills[index].Power);
        }
    }
}
