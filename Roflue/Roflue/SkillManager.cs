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
            AllSkills.Add(heal);
        }

        public enum SkillName
        {
            Fireball,
            Heal
        }

        public TypeComparator TypeComparator { get; private set; } = new();

        public List<Skill> AllSkills { get; set; }

        Skill fireBall = new Skill(SkillName.Fireball, "Fireball inflict damage", 10, 100, 10, Skill.AuthorizedFighter.PLAYER, ElementType.FIRE);
        Skill heal = new Skill(SkillName.Heal, "Heal regain health", 5, 100, 10, Skill.AuthorizedFighter.PLAYER, ElementType.WATER);
        

        public void LearnNewSkill(Fighter fighter, int allSkillIndex)
        {
            //if (fighter.ListLearnedSkill[index] != null)
            //    DeleteSkill(fighter, index);

            if (fighter.EntityType == entityType.PLAYER && AllSkills[allSkillIndex].ActualAuthorizedFighter == Skill.AuthorizedFighter.ENNEMY) return;
            if (fighter.EntityType == entityType.ENNEMY && AllSkills[allSkillIndex].ActualAuthorizedFighter == Skill.AuthorizedFighter.PLAYER) return;

            fighter.ListLearnedSkill.Add(AllSkills[allSkillIndex]);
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


            switch (caster.ListLearnedSkill[index].Name)
            {
                case SkillName.Fireball:
                    FireBall(caster, target, index);
                    break;

                case SkillName.Heal:
                    Heal(caster, target, index);
                    break;

                default:
                    break;
            }

            caster.StatsManager.SetActualStat(ActualStat.ACTUAL_MANA, -caster.ListLearnedSkill[index].ManaCost);
        }

        private void FireBall(Fighter caster, Fighter target, int index)
        {
            Console.WriteLine($"{caster.Name} cast {caster.ListLearnedSkill[index].Name} on {target.Name} !");

            float multiplierElem = TypeComparator.GetMultiplierByCompareType(caster._elemType, target._elemType);

            target.StatsManager.TakeDamage(caster.ListLearnedSkill[index].Power * multiplierElem);
            //target.ApplyStatus("Burn");
        }

        private void Heal(Fighter caster, Fighter target, int index)
        {
            Console.WriteLine($"{caster.Name} heal {target.Name} !");
            target.StatsManager.Heal(-caster.ListLearnedSkill[index].Power);
        }
    }
}
