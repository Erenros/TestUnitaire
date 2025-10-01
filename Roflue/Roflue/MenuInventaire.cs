using System;
using System.Collections.Generic;
using System.Linq;
using FF7_Temporary;

namespace GameConsole.MenusSystem
{
    // Menu Inventaire : affiche jusqu'à 9 items, mappés sur D1..D9.
    public class MenuInventaire : Menus
    {
        // Mappe la touche 1..9 vers l'index logique d'inventaire
        private Dictionary<ConsoleKey, int> _slotToIndex = new();
        private string _info = string.Empty;

        public MenuInventaire(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();

            // Récupère l'inventaire du GameManager
            var inv = FF7_Temporary.GameManager.GetInstance().GetInventoryRef();

            var entries = inv.GetEntriesSortedByName(); // (index, item, qty), trié par nom

            WriteCentered("=== INVENTAIRE ===", 1);

            if (entries.Count == 0)
            {
                WriteAt(2, 3, "Inventaire vide. [Echap] pour revenir.");
                return;
            }

            _slotToIndex.Clear();

            int maxDisplay = Math.Min(9, entries.Count);
            int startY = 3;

            for (int i = 0; i < maxDisplay; i++)
            {
                var (index, item, qty) = entries[i];

                // Touche associée : D1..D9
                ConsoleKey key = (ConsoleKey)((int)ConsoleKey.D1 + i);
                _slotToIndex[key] = index;

                // Mise en page simple : "[1] Nom ........ xQté"
                string left = $"[{i + 1}] {item.Name}";
                string right = $"x{qty}";

                int y = startY + i * 2;
                WriteLineWithRightJustify(2, y, left, right);
            }

            WriteAt(2, startY + maxDisplay * 2 + 5, "                                          [Echap] retour");
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            // Retour
            if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchTo(MenuManager.IndexMenu.Principal);
                return;
            }

            // Utilisation 1..9
            if (_slotToIndex.TryGetValue(key.Key, out int invIndex))
            {
                var inv = FF7_Temporary.GameManager.GetInstance().GetInventoryRef();
                bool ok = inv.UseItem(invIndex);

                // Feedback simple + redraw
                Console.SetCursorPosition(2, Console.WindowHeight - 2);
                if (ok) Console.Write("Item utilisé ✔           ");
                else Console.Write("Impossible d'utiliser cet item.           ");

                Draw();
            }
        }

        private static void WriteAt(int x, int y, string text)
        {
            if (y < 0 || y >= Console.WindowHeight) return;
            if (x < 0 || x >= Console.WindowWidth) return;
            Console.SetCursorPosition(Math.Min(x, Console.WindowWidth - 1), y);

            int maxLen = Math.Max(0, Console.WindowWidth - x);
            if (text.Length > maxLen) text = text.Substring(0, maxLen);

            Console.Write(text);
        }

        private static void WriteCentered(string text, int y)
        {
            int width = Console.WindowWidth;
            int x = Math.Max(0, (width - text.Length) / 2);
            WriteAt(x, y, text);
        }

        private static void WriteLineWithRightJustify(int xLeft, int y, string left, string right)
        {
            if (y < 0 || y >= Console.WindowHeight) return;

            // Efface la ligne
            Console.SetCursorPosition(0, y);
            Console.Write(new string(' ', Console.WindowWidth));

            WriteAt(xLeft, y, left);

            int xRight = Math.Max(xLeft + left.Length + 1, Console.WindowWidth - right.Length - 2);
            WriteAt(xRight, y, right);
        }
    }
}
