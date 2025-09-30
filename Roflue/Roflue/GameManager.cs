using ConsoleApp2;
using Roflue;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.EntityManager;
using static System.Net.Mime.MediaTypeNames;

namespace FF7_Temporary
{
    internal sealed class GameManager
    {
        
        public GameManager()
        {
            if (_instance != null)
            {
                //destroy this
            }
        }

        EntityManager _entityManager;
        Grid _grid;
        GameState _gameState;
        Map _gamemap;
        ImageParser _imageParser;
        MapRenderer _maprenderer;

        private static GameManager _instance;
        public static GameManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new GameManager();
            }
            return _instance;
        }
        
        public void InitGame()
        {
            _entityManager = new EntityManager();
            _gameState = new GameState();
            _imageParser = new ImageParser();

            _gamemap = _imageParser.Parse(@"\..\..\..\Src\MapTest.png");

            _maprenderer = new MapRenderer(60, 30, _gamemap);
            Console.SetWindowSize(60, 30);
            Console.SetBufferSize(60, 30);
            _maprenderer.printgame(30/2, 15, 50, 50);
        }

        public void GameLoop()
        {
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", new Vector2(0, 0), new Vector2(1, 1));
            _entityManager.CreateEntity(EntityManager.entityType.ENNEMI, "b", new Vector2(1, 1), new Vector2(2, 2));
            _grid = new Grid(7, 3);

            //foreach (var entity in _entityManager.GetEntityList().Values)
            //{
            //    int gx = (int)entity.Pos.X;
            //    int gy = (int)entity.Pos.Y;

            //    _grid.PlaceEntity(gx, gy, entity.Symbol);
            //}
            string inputPlayer;

            while (_gameState._actualGameState != GameState.GState.EXIT)
            {
                _gameState.ChangeState(GameState.GState.EXIT);
                switch (_gameState._actualGameState)
                {
                    case GameState.GState.MAINMENU:
                        break;
                    case GameState.GState.TEAMMENU:
                        break;
                    case GameState.GState.DUNGEON:
                        break;
                    case GameState.GState.FIGHT:
                        break;
                    case GameState.GState.EXIT:
                        break;
                }
                _grid.UpdateGrid(_entityManager.GetEntityDictionary());


                //Console.WriteLine("a to quit game");
                //Console.WriteLine("zqsd to move");
                //inputPlayer = Console.ReadLine();
                //if (inputPlayer == "a") break;
                //if (inputPlayer == "d")
                //    _entityManager.GetPlayer().Pos = new Vector2(2,2);

                //UPDATE MAP


                _maprenderer.printgame(15, 7, 10, 10);
                inputPlayer = Console.ReadLine();

            }
        }

        public void QuitGame()
        {
        }

        public void GameOver()
        {
        }

        
    }
}
