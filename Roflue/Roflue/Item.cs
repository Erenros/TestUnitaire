using System;
using System.Numerics;

namespace FF7_Temporary
{
    // Type d’utilisation de l’Item (catégorie).
    public enum ItemUsageType
    {
        Bonus,        // Ex: Potion de Soin (+20 HP), Potion de Force (+20 Force)
        Malus,        // Ex: Potion de Ralentissement (-20 Vitesse pour les ennemis)
        Consommable,  // Ex: Artefact Maudit (effet spécial terrain/adversaire)
        Ressource     // Ex: Clef (utilisé ailleurs, pas d’effet direct)
    }

    // Un Item du jeu. Hérite de Entity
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
                case ItemUsageType.Bonus:
                    Console.WriteLine($" \n [ITEM] {Name} (BONUS) : +{Valeur} appliqué à notre équipe.");
                    //Application de l'effet de soin ou de boost sur une entité
                    break;

                case ItemUsageType.Malus:
                    Console.WriteLine($" \n [ITEM] {Name} (MALUS) : -{Valeur} appliqué aux ennemis.");
                    //Application de l'effet de malus sur une entité
                    break;

                case ItemUsageType.Consommable:
                    Console.WriteLine($" \n[ITEM] {Name} (CONSOMMABLE) déclenche son effet spécial !");
                    //Autre switch dans la continuité pour l'effet spécial en question ?
                    //ex: case: ArtefactMaudit --> Ennemy = 0 HP
                    break;

                case ItemUsageType.Ressource:
                    Console.WriteLine($" \n[ITEM] {Name} (RESSOURCE) – pas d’effet direct.");
                    break;
            }
        }

        public override string ToString()
            => $"{Name} [{TypeUtilisation}] (Val={Valeur})";
    }
}
