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
            AllSkills.Add(trucDeOuf);
        }

        public enum SkillName
        {
            FIREBALL,
            HEAL,
            TRUCDEOUF
        }

        public TypeComparator TypeComparator { get; private set; } = new();

        public List<Skill> AllSkills { get; set; }

        Skill fireBall = new Skill(SkillName.FIREBALL, "Fireball inflict damage", 10, 100, 10, Skill.AuthorizedFighter.PLAYER, ElementType.FIRE);
        Skill heal = new Skill(SkillName.HEAL, "Heal regain health", 5, 100, 10, Skill.AuthorizedFighter.PLAYER, ElementType.WATER);
        Skill trucDeOuf = new Skill(SkillName.TRUCDEOUF, "On est la hein", 1000, 100, 0, Skill.AuthorizedFighter.PLAYER, ElementType.GROUND);
        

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
                case SkillName.FIREBALL:
                    FireBall(caster, target, index);
                    break;
                case SkillName.HEAL:
                    Heal(caster, target, index);
                    break;
                case SkillName.TRUCDEOUF:
                    TrucDeOuf(caster, target, index);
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

        private void TrucDeOuf(Fighter caster, Fighter target, int index)
        {
            Console.WriteLine($"{caster.Name} deals too much damage on {target.Name} !");
            target.StatsManager.TakeDamage(caster.ListLearnedSkill[index].Power);
        }
    }
}
