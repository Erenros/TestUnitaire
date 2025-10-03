// Item.cs
using System;
using System.Numerics;

namespace Roflue
{
    public enum ItemUsageType { BONUS, MALUS, CONSOMMABLE, RESSOURCE }

    internal class Item : Entity
    {
        public ItemUsageType TypeUtilisation { get; }
        public int Valeur { get; }
        public string Description { get; }

        public Item(int id, string name, Vector2 pos, int valeur, ItemUsageType type, string description = "")
            : base(id, name, pos, new Vector2(1, 1), EntityManager.entityType.ITEM)
        {
            Valeur = valeur;
            TypeUtilisation = type;
            Description = description ?? string.Empty;
        }

        public void Use(Entity target)
        {
            if (target is not Fighter fighter)
            {
                Console.WriteLine($"[ITEM] {Name}: cible invalide (non-Fighter).");
                return;
            }

            switch (Name)
            {
                case "Potion de Soin":
                    ApplyHealHP(fighter, Valeur);
                    break;

                case "Potion de Force":
                    ApplyPermanentAttackBuff(fighter, Valeur);
                    break;

                default:
                    switch (TypeUtilisation)
                    {
                        case ItemUsageType.CONSOMMABLE:
                            Console.WriteLine($"[ITEM] {Name}: effet consommable non implémenté.");
                            break;
                        case ItemUsageType.BONUS:
                        case ItemUsageType.MALUS:
                        case ItemUsageType.RESSOURCE:
                            Console.WriteLine($"[ITEM] {Name}: aucun effet spécifique implémenté.");
                            break;
                    }
                    break;
            }
        }

        private static void ApplyHealHP(Fighter target, int amount)
        {
            float maxHP = target.StatsManager.GetMaxStat(MaxStatType.HP);
            float curHP = target.StatsManager.GetActualStat(ActualStat.ACTUAL_HP);

            float newHP = MathF.Min(maxHP, curHP + amount);
            target.StatsManager.SetActualStat(ActualStat.ACTUAL_HP, newHP);

            Console.WriteLine($"{target.Name} récupère {(int)(newHP - curHP)} HP (→ {newHP}/{maxHP}).");
        }

        private static void ApplyPermanentAttackBuff(Fighter target, int amount)
        {
            float oldMax = target.StatsManager.GetMaxStat(MaxStatType.ATTACK);
            float newMax = oldMax + amount;
            target.StatsManager.SetMaxStat(MaxStatType.ATTACK, newMax);

            float curAtk = target.StatsManager.GetActualStat(ActualStat.ACTUAL_ATTACK);
            float newCur = MathF.Min(newMax, curAtk + amount);
            target.StatsManager.SetActualStat(ActualStat.ACTUAL_ATTACK, newCur);

            Console.WriteLine($"{target.Name} gagne +{amount} ATTACK permanent (--> {newCur}/{newMax}).");
        }

        public override string ToString() => $"{Name} [{TypeUtilisation}] (Val={Valeur})";
    }
}
