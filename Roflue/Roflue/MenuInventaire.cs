using System;
using System.Collections.Generic;
using Roflue;

namespace GameConsole.MenusSystem
{
    //Displays up to 9 items with quantity > 0 (keys 1..9 / NumPad1..9).
    //Pressing the associated key “uses” the item and then decrements the quantity by 1.

    public sealed class MenuInventaire : Menus
    {
        private readonly Dictionary<ConsoleKey, int> _slotToInvIndex;
        private string _info;

        public MenuInventaire(MenuManager manager) : base(manager) 
        {
            _slotToInvIndex = new Dictionary<ConsoleKey, int>();
            _info = string.Empty;
        }

        public override void Activate()
        {
            _info = string.Empty;

            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== INVENTORY ===", 1);

            var inv = GameManager.Instance.GetInventoryRef();
            var entries = inv.GetEntriesWithStockSortedByName();

            _slotToInvIndex.Clear();
            int line = 3;
            int slot = 1;

            if (entries.Count == 0)
            {
                WriteCentered("[No items in stock]", line++);
            }
            else
            {
                foreach (var (index, item, qty) in entries)
                {
                    if (slot > 9) break;

                    //Assign the “1..9” AND “NumPad1..9” keys to the same item
                    var keyMain = (ConsoleKey)((int)ConsoleKey.D0 + slot);
                    var keyPad = (ConsoleKey)((int)ConsoleKey.NumPad0 + slot);
                    _slotToInvIndex[keyMain] = index;
                    _slotToInvIndex[keyPad] = index;

                    WriteAt(2, line, $"[{slot}] {item.Name}");
                    WriteAt(Console.WindowWidth - 10, line, $"x{qty}");
                    line++;
                    slot++;
                }
            }

            line += 1;

            WriteAt(2, line++, "                                    Escape: Back");

            if (!string.IsNullOrEmpty(_info))
                WriteAt(2, line, _info);
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchMenu(MenuManager.IndexMenu.MAIN);

                return;
            }

            if (_slotToInvIndex.TryGetValue(key.Key, out var invIndex))
            {
                var inv = GameManager.Instance.GetInventoryRef();
                var item = inv.GetItem(invIndex);

                //Simulate use
                //------------------------------------------
                // --> No effect for now
                //------------------------------------------

                item.Use();
                inv.Remove(invIndex, 1);

                int qtyAfter = inv.GetQuantity(invIndex);
                _info = $"Use: {item.Name}. Remaining quantity: {qtyAfter}";

                Draw();
            }
        }
    }
}
