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
            WriteCentered("=== PARAMETRES ===", 1);

            int y = 4;
            WriteAt(2, y++, "[1] Sauvegarder");
            WriteAt(2, y++, "[2] Charger une partie");
            WriteAt(2, y++, "[3] Nouvelle partie");
            WriteAt(2, y++, "[4] Quitter");
            y++;
            WriteAt(2, y, "Echap: Retour");
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    Manager.SwitchTo(MenuManager.IndexMenu.Save);
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Manager.SwitchTo(MenuManager.IndexMenu.Load);
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:

                    // Réinitialise l’état du jeu
                    // Actuellement reset l'inventaire
                    var gm = FF7_Temporary.GameManager.GetInstance();
                    gm.GetInventoryRef().RestoreQuantitiesByName(new System.Collections.Generic.Dictionary<string, int>());
                    Draw();
                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Environment.Exit(0);
                    break;

                case ConsoleKey.Escape:
                    Console.Clear();
                    Manager.SwitchTo(MenuManager.IndexMenu.Principal);
                    break;
            }
        }
    }
}
