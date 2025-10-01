using FF7_Temporary;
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

        public void HandleInput(GameState.GState gameState)
        {
            ConsoleKey key = Console.ReadKey(false).Key;

            switch (gameState)
            {
                case GameState.GState.MAINMENU:
                    break;
                case GameState.GState.TEAMMENU:
                    break;
                case GameState.GState.DUNGEON:

                    ReadMoveInput(key);

                    break;
                case GameState.GState.FIGHT:
                    break;
                case GameState.GState.EXIT:
                    break;
            }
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
            else
            {
                moveInputs.X = 0;
            }

            if (key == ConsoleKey.DownArrow) //Down_arrow
            {
                moveInputs.Y = 1;
            }
            else if (key == ConsoleKey.UpArrow) //Up_arrow
            {
                moveInputs.Y = -1;
            }
            else
            {
                moveInputs.Y = 0;
            }
        }
    }
}
