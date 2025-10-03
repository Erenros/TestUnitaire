using Roflue;
using System;
using System.Collections.Generic;

namespace GameConsole.MenusSystem
{
    public sealed class MenuEquipe : Menus
    {
        private readonly List<Fighter> teamMembers = new();

        public MenuEquipe(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            RebuildTeamCache();
            Draw();
        }

        public override void Deactivate() => base.Deactivate();

        private void RebuildTeamCache()
        {
            teamMembers.Clear();

            EntityManager entityManager = EntityManager.GetInstance();
            Dictionary<EntityManager.entityType, Entity> entityDictionary = entityManager.GetEntityDictionary();

            AddIfFighter(entityDictionary, EntityManager.entityType.SORCERER);
            AddIfFighter(entityDictionary, EntityManager.entityType.KNIGHT);

            if (teamMembers.Count > 9)
                teamMembers.RemoveRange(9, teamMembers.Count - 9);
        }

        private void AddIfFighter(
            Dictionary<EntityManager.entityType, Entity> entityDictionary,
            EntityManager.entityType key)
        {
            if (entityDictionary.TryGetValue(key, out Entity entity) && entity is Fighter fighter)
            {
                teamMembers.Add(fighter);
            }
        }

        public override void Draw()
        {
            Console.Clear();

            WriteCentered($"=== {Manager.GetName(MenuManager.IndexMenu.TEAM)} ===", 1);

            int y = 3;
            if (teamMembers.Count == 0)
            {
                WriteCentered("[Aucune entité dans l’équipe]", y++);
            }
            else
            {
                for (int i = 0; i < teamMembers.Count; i++)
                {
                    Fighter fighter = teamMembers[i];
                    string typeLabel = fighter.ElemType.ToString();
                    WriteAt(2, y++, $"[{i + 1}] {fighter.Name}  ({typeLabel})");
                }
            }

            y += 1;
            WriteAt(2, y, "Escape: Back");
        }

        public override void HandleInput(ConsoleKey key)
        {
            if (key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchMenu(MenuManager.IndexMenu.MAIN);
                return;
            }

            int index = key switch
            {
                ConsoleKey.D1 or ConsoleKey.NumPad1 => 1,
                ConsoleKey.D2 or ConsoleKey.NumPad2 => 2,
                ConsoleKey.D3 or ConsoleKey.NumPad3 => 3,
                ConsoleKey.D4 or ConsoleKey.NumPad4 => 4,
                ConsoleKey.D5 or ConsoleKey.NumPad5 => 5,
                ConsoleKey.D6 or ConsoleKey.NumPad6 => 6,
                ConsoleKey.D7 or ConsoleKey.NumPad7 => 7,
                ConsoleKey.D8 or ConsoleKey.NumPad8 => 8,
                ConsoleKey.D9 or ConsoleKey.NumPad9 => 9,
                _ => -1
            };

            if (index >= 1 && index <= teamMembers.Count)
            {
                var fighter = teamMembers[index - 1];
                MenuStats.SetTarget(fighter);
                Manager.SwitchMenu(MenuManager.IndexMenu.STATS);
            }
        }

    }
}
