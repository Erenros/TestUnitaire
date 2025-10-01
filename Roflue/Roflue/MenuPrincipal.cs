using System;
using System.Text;

namespace GameConsole.MenusSystem
{
    public sealed class MenuPrincipal : Menus
    {
        public MenuPrincipal(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            FillMenuArea(ConsoleColor.Black, ConsoleColor.Gray);

            // Ligne 1 : 1  INVENTAIRE   2   EQUIPE   3   PARAMETRE
            string line1 = "1 :  INVENTAIRE    2 :   EQUIPE    3 :   PARAMETRE";

            // Ligne 2 : DEPLACEMENT:   Z  Q  S  D
            string line2 = "DEPLACEMENT:    Z    Q    S    D";

            // Cadre Menu
            int areaLeft = 1;
            int areaRight = Console.WindowWidth - 2;
            int areaWidth = Math.Max(0, areaRight - areaLeft + 1);

            // Position verticale dans les 9 lignes du menu
            int y1 = Top + 2;    // un peu sous la bordure haute
            int y2 = Top + 5;    // espace puis 2e ligne

            // Centrage horizontal
            int x1 = areaLeft + Math.Max(0, (areaWidth - line1.Length) / 2);
            int x2 = areaLeft + Math.Max(0, (areaWidth - line2.Length) / 2);

            WriteAt(x1, y1, line1, ConsoleColor.Black, ConsoleColor.Gray);
            WriteAt(x2, y2, line2, ConsoleColor.Black, ConsoleColor.Gray);
        }




        public override void HandleInput(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    Manager.SwitchTo(MenuManager.IndexMenu.Inventaire);
                    return;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Manager.SwitchTo(MenuManager.IndexMenu.Equipe);
                    return;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Manager.SwitchTo(MenuManager.IndexMenu.Parametre);
                    return;
            }
        }


        private static void WriteAt(int x, int y, string text,
            ConsoleColor? fg = null, ConsoleColor? bg = null)
        {
            if (y < 0 || y >= Console.WindowHeight) return;
            if (x < 0 || x >= Console.WindowWidth) return;

            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;

            if (fg.HasValue) Console.ForegroundColor = fg.Value;
            if (bg.HasValue) Console.BackgroundColor = bg.Value;

            Console.SetCursorPosition(Math.Min(x, Console.WindowWidth - 1), y);
            Console.Write(text.Length > 0 ? text.Substring(0, Math.Max(0, Math.Min(text.Length, Console.WindowWidth - x))) : "");

            Console.ForegroundColor = oldFg;
            Console.BackgroundColor = oldBg;
        }

        private void FillMenuArea(ConsoleColor border, ConsoleColor fill)
        {
            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;

            Console.ForegroundColor = border;
            Console.BackgroundColor = fill;

            for (int y = Top; y < Top + MenuHeight; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            Console.ForegroundColor = oldFg;
            Console.BackgroundColor = oldBg;
        }
    }
}
