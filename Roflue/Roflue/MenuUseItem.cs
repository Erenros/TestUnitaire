// MenuUseItem.cs
using System;
using System.Collections.Generic;
using GameConsole.MenusSystem;
using Roflue;

namespace GameConsole.MenusSystem
{
    public sealed class MenuUseItem : Menus
    {
        private static Item? s_PendingItem;
        private static int s_PendingInvIndex = -1;
        internal static void SetPending(Item item, int invIndex)
        {
            s_PendingItem = item ?? throw new ArgumentNullException(nameof(item));
            s_PendingInvIndex = invIndex;
        }

        private Item? _item;
        private readonly List<Fighter> _targets = new();

        public MenuUseItem(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();

            _item = s_PendingItem;
            s_PendingItem = null;

            _targets.Clear();
            var _entityManager = Roflue.EntityManager.GetInstance();
            var _sorcerer = _entityManager.GetSorcerer();
            var _knight = _entityManager.GetKnight();
            if (_sorcerer != null) _targets.Add(_sorcerer);
            if (_knight != null) _targets.Add(_knight);

            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            Console.WriteLine("=== USE ITEM ===");
            Console.WriteLine();

            if (_item == null)
            {
                Console.WriteLine("(No Object Selct)");
                Console.WriteLine();
                Console.WriteLine("[Escao] Back");
                return;
            }

            Console.WriteLine($"Item : {_item.Name}  (Value: {_item.Valeur}, Type: {_item.TypeUtilisation})");
            Console.WriteLine("Take Target:");
            Console.WriteLine();

            for (int i = 0; i < _targets.Count && i < 9; i++)
            {
                var keyNum = i + 1;
                Console.WriteLine($"[{keyNum}] {_targets[i].Name} ({_targets[i].ElemType})");
            }

            Console.WriteLine();
            Console.WriteLine("[Escap] Back");
        }

        public override void HandleInput(ConsoleKey key)
        {
            if (key == ConsoleKey.Escape)
            {
                Manager.SwitchMenu(MenuManager.IndexMenu.INVENTORY);
                return;
            }

            if (_item == null || s_PendingInvIndex < 0) return;

            // 1..9
            int chosen = -1;
            if (key >= ConsoleKey.D1 && key <= ConsoleKey.D9) chosen = (int)key - (int)ConsoleKey.D1;
            else if (key >= ConsoleKey.NumPad1 && key <= ConsoleKey.NumPad9) chosen = (int)key - (int)ConsoleKey.NumPad1;
            if (chosen < 0) return;

            if (chosen < _targets.Count)
            {
                var target = _targets[chosen];
                _item.Use(target);

                var inv = GameManager.Instance.GetInventoryRef();
                inv.Remove(s_PendingInvIndex, 1);

                Manager.SwitchMenu(MenuManager.IndexMenu.INVENTORY);
            }
        }
    }
}
