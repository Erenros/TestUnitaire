using System;

namespace GameConsole.MenusSystem
{
    public sealed class MenuEquipe : Menus
    {
        public MenuEquipe(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            Console.SetCursorPosition(2, 2);
            Console.Write("Welcome to the Team menu");
            Console.SetCursorPosition(2, 4);
            Console.Write("[Escape] Back / [1] Input test");
        }

        public override void HandleInput(ConsoleKey key)
        {
            if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
            {
                Console.SetCursorPosition(2, 6);
                Console.Write("Yes, yes, I'm in the Team Menu.       ");
            }
            else if (key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchMenu(MenuManager.IndexMenu.MAIN);
            }
        }
    }
}
