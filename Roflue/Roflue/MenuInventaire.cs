using System;
using System.Collections.Generic;
using FF7_Temporary;

namespace GameConsole.MenusSystem
{
    // Affiche jusqu’à 9 items avec quantité > 0 (touches 1..9 / NumPad1..9).
    // Appuyer sur la touche associée "utilise" l'objet puis décrémente la quantité de 1.

    public sealed class MenuInventaire : Menus
    {
        private readonly Dictionary<ConsoleKey, int> _slotToInvIndex = new();
        private string _info = string.Empty;

        public MenuInventaire(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            _info = string.Empty;
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== INVENTAIRE ===", 1);

            var inv = GameManager.GetInstance().GetInventoryRef();
            var entries = inv.GetEntriesWithStockSortedByName();

            _slotToInvIndex.Clear();
            int line = 3;
            int slot = 1;

            if (entries.Count == 0)
            {
                WriteCentered("[Aucun objet en stock]", line++);
            }
            else
            {
                foreach (var (index, item, qty) in entries)
                {
                    if (slot > 9) break;

                    // Associer la touche "1..9" ET "NumPad1..9" au même item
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
            WriteAt(2, line++, "                                    Echap: Retour");
            if (!string.IsNullOrEmpty(_info))
                WriteAt(2, line, _info);
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchTo(MenuManager.IndexMenu.Principal);
                return;
            }

            if (_slotToInvIndex.TryGetValue(key.Key, out var invIndex))
            {
                var gm = GameManager.GetInstance();
                var inv = gm.GetInventoryRef();
                var item = inv.GetItem(invIndex);

                // Simuler l'utilisation
                //------------------------------------------
                // --> Aucun effet réel pour le moment
                //------------------------------------------

                item.Use();
                inv.Remove(invIndex, 1);

                int qtyAfter = inv.GetQuantity(invIndex);
                _info = $"Utilisé: {item.Name}. Quantité restante: {qtyAfter}";

                Draw();
            }
        }
    }
}
