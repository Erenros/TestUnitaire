using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.EntityManager;

namespace FF7_Temporary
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
                fighter._skills.Insert(index, skill);
            }
        }

        public void DeleteSkill(Fighter fighter, int index)
        {
            fighter._skills.RemoveAt(index);
        }

        public void UseSkill(Fighter caster, Fighter target, int index)
        {
            if (caster._statsManager.GetActualStat(ActualStat.ACTUAL_MP) < caster._skills[index].ManaCost)
            {
                Console.WriteLine($"{caster.Name} not enough mana for {caster._skills[index].Name} !");
                return;
            }

            caster._statsManager.SetActualStat(ActualStat.ACTUAL_MP, -caster._skills[index].ManaCost);

            switch (caster._skills[index].Name)
            {
                case "Fireball":
                    Console.WriteLine($"{caster.Name} cast {caster._skills[index].Name} on {target.Name} !");
                    target._statsManager.TakeDamage(caster._skills[index].Power);
                    //target.ApplyStatus("Burn");
                    break;

                case "Heal":
                    Console.WriteLine($"{caster.Name} heal {target.Name} !");
                    target._statsManager.Heal(-caster._skills[index].Power);
                    break;

                default:
                    Console.WriteLine($"{caster.Name} use {caster._skills[index].Name} (default).");
                    target._statsManager.TakeDamage(caster._skills[index].Power);
                    break;
            }
        }

    }
}
