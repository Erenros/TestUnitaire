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

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.D1 || key.Key == ConsoleKey.NumPad1)
            {
                Console.SetCursorPosition(2, 6);
                Console.Write("Yes, yes, I'm in the Team Menu.       ");
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchMenu(MenuManager.IndexMenu.MAIN);
            }
        }
    }
}
