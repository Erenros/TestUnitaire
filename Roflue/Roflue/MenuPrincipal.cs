using System;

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

            string line1 = "1 :  INVENTORY    2 :   TEAM    3 :   PARAMETER";
            string line2 = "MOVEMENT:    Z    Q    S    D";

            int areaLeft = 1;
            int areaRight = Console.WindowWidth - 2;
            int areaWidth = Math.Max(0, areaRight - areaLeft + 1);

            //Vertical centering
            int y1 = Top + 2;
            int y2 = Top + 5;

            //Horizontal centering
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
                    Manager.SwitchMenu(MenuManager.IndexMenu.INVENTORY);
                    return;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Manager.SwitchMenu(MenuManager.IndexMenu.TEAM);
                    return;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Manager.SwitchMenu(MenuManager.IndexMenu.PARAMETER);
                    return;
            }
        }
    }
}
