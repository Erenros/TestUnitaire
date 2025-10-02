using System;
using System.Numerics;

namespace Roflue
{
    public enum ItemUsageType
    {
        BONUS,
        MALUS,
        CONSOMMABLE,
        RESSOURCE
    }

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

        public void Use()
        {
            switch (TypeUtilisation)
            {
                case ItemUsageType.BONUS:
                    Console.WriteLine($" \n [ITEM] {Name} (BONUS) : +{Valeur} applied to our team.");
                    break;

                case ItemUsageType.MALUS:
                    Console.WriteLine($" \n [ITEM] {Name} (MALUS) : -{Valeur} applied to our ennemies.");
                    break;

                case ItemUsageType.CONSOMMABLE:
                    Console.WriteLine($" \n[ITEM] {Name} (CONSOMMABLE) activates its special effect !");
                    //Autre switch dans la continuité pour l'effet spécial en question ?
                    //ex: case: ArtefactMaudit --> Ennemy = 0 HP
                    break;

                case ItemUsageType.RESSOURCE:
                    Console.WriteLine($" \n[ITEM] {Name} (RESSOURCE) - no direct effect.");
                    break;
            }
        }

        public override string ToString()
            => $"{Name} [{TypeUtilisation}] (Val={Valeur})";
    }
}
