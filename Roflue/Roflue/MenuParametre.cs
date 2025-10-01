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
            Console.SetCursorPosition(2, 2);
            Console.Write("Bienvenue dans le menu Parametre");
            Console.SetCursorPosition(2, 4);
            Console.Write("[Echap] Retour / [1] Test d'input");
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.D1 || key.Key == ConsoleKey.NumPad1)
            {
                Console.SetCursorPosition(2, 6);
                Console.Write("Oui oui je suis dans le MenuParametre     ");
            }
            else if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchTo(MenuManager.IndexMenu.Principal);
            }
        }
    }
}
