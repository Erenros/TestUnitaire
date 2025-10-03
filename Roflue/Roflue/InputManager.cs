using GameConsole.MenusSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Roflue
{
    internal class InputManager
    {

        public Vector2 moveInputs = new Vector2();
        public int FightKey = -1;

        public void HandleInput(GameState.GState gameState, MenuManager menumanager)
        {

            ConsoleKey key = ConsoleKey.None;
            FightKey = -1;
            moveInputs = Vector2.Zero;

            if (!Console.KeyAvailable)
            { 
                return;
            }

            key = Console.ReadKey(true).Key;

            switch (gameState)
            {
                case GameState.GState.EXPLORATION:
                    ReadMoveInput(key);
                    break;
                case GameState.GState.MENU:
                    break;
                case GameState.GState.FIGHT:
                    ReadFightInput(key);
                    break;
            }

            menumanager.HandleActiveMenuInput(key);
        }

        private void ReadMoveInput(ConsoleKey key)
        {
            if (key == ConsoleKey.RightArrow) //R_arrow
            {
                moveInputs.X = 1;
            }
            else if (key == ConsoleKey.LeftArrow) //L_arrow
            {
                moveInputs.X = -1;
            }

            if (key == ConsoleKey.DownArrow) //Down_arrow
            {
                moveInputs.Y = 1;
            }
            else if (key == ConsoleKey.UpArrow) //Up_arrow
            {
                moveInputs.Y = -1;
            }
        }
        private void ReadFightInput(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.D0:
                case ConsoleKey.NumPad0: FightKey = 0; break;

                case ConsoleKey.D1:
                case ConsoleKey.NumPad1: FightKey = 1; break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2: FightKey = 2; break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3: FightKey = 3; break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4: FightKey = 4; break;

                case ConsoleKey.D5:
                case ConsoleKey.NumPad5: FightKey = 5; break;

                case ConsoleKey.D6:
                case ConsoleKey.NumPad6: FightKey = 6; break;

                case ConsoleKey.D7:
                case ConsoleKey.NumPad7: FightKey = 7; break;

                case ConsoleKey.D8:
                case ConsoleKey.NumPad8: FightKey = 8; break;

                case ConsoleKey.D9:
                case ConsoleKey.NumPad9: FightKey = 9; break;

                default:
                    FightKey = -1;
                    break;
            }
        }

    }
}
