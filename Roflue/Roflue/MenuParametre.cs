using Roflue;
using System;

namespace GameConsole.MenusSystem
{
    public sealed class MenuParametre : Menus
    {
        public MenuParametre(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== PARAMETERS ===", 1);

            int y = 4;
            WriteAt(2, y++, "[1] SAVE");
            WriteAt(2, y++, "[2] Load Game");
            WriteAt(2, y++, "[3] New Game");
            WriteAt(2, y++, "[4] Exit");
            y++;
            WriteAt(2, y, "Escape: Back");
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    Manager.SwitchMenu(MenuManager.IndexMenu.SAVE);
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Manager.SwitchMenu(MenuManager.IndexMenu.LOAD);
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:

                    //Resets the game state
                    //Currently resets the inventory
                    GameManager.Instance.GetInventoryRef().RestoreQuantitiesByName(new System.Collections.Generic.Dictionary<string, int>());
                    Draw();
                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Environment.Exit(0);
                    break;

                case ConsoleKey.Escape:
                    Console.Clear();
                    Manager.SwitchMenu(MenuManager.IndexMenu.MAIN);
                    break;
            }
        }
    }
}
