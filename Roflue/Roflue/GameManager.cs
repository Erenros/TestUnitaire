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
        MapManager _mapmanager;
        InputManager _inputManager;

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
            _inputManager = new InputManager();

            System.Console.OutputEncoding = System.Text.Encoding.UTF8;


            _gamemap = _imageParser.Parse(@"\..\..\..\Src\MapTest.png");

            int WindowWidth = 60;
            int WindowHeight = 30;

            _mapmanager = new MapManager(WindowWidth, WindowHeight, _gamemap, WindowWidth/4, WindowHeight/2);
            Console.SetWindowSize(WindowWidth, WindowHeight);
            Console.SetBufferSize(WindowWidth, WindowHeight);

            Console.CursorVisible = false;

        }

        public void GameLoop()
        {
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", _mapmanager.GetPlayerSpawnPoint(), new Vector2(1, 1));

            List<Vector2> ennemyspawnpoints = _mapmanager.GetEnnemySpawnPoints();

            _entityManager.CreateEntity(EntityManager.entityType.ENNEMI, "b", ennemyspawnpoints[0], new Vector2(1, 1));
            //_grid = new Grid(7, 3);

            //foreach (var entity in _entityManager.GetEntityList().Values)
            //{
            //    int gx = (int)entity.Pos.X;
            //    int gy = (int)entity.Pos.Y;

            //    _grid.PlaceEntity(gx, gy, entity.Symbol);
            //}
            string inputPlayer;
            Entity Player = _entityManager.GetPlayer();

            while (_gameState._actualGameState != GameState.GState.EXIT)
            {
                _gameState.ChangeState(GameState.GState.DUNGEON);
                //_gameState.ChangeState(GameState.GState.FIGHT);

                _inputManager.HandleInput(_gameState._actualGameState);

                switch (_gameState._actualGameState)
                {
                    case GameState.GState.MAINMENU:
                        break;
                    case GameState.GState.TEAMMENU:
                        break;
                    case GameState.GState.DUNGEON:

                        Player.Pos += _inputManager.moveInputs;
                        if (_mapmanager.HitWall(Player.Pos))
                        {
                            Player.Pos -= _inputManager.moveInputs;
                        }
                        _mapmanager.printmap(Player.Pos.X, Player.Pos.Y);

                        break;
                    case GameState.GState.FIGHT:

                        Console.Clear();
                        //Console.Write("⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⡠⠤⠒⠒⠈⠉⠉⠉⠉⠉⠐⠒⠢⠤⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⢀⣤⠖⠊⠉⠉⠉⠉⠙⠲⣄⠂⠂⠂⠌⠂⠂⠂⠂⠂⠂⠂⠂⣠⠞⠉⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠙⠢⣄⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⢰⡟⠂⠂⠂⠂⠂⠂⠂⠂⠂⠸⣧⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣼⠁⠂⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠘⣆⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⢻⡇⠂⠂⠂⠂⠂⠂⠂⠂⠂⢠⡿⠂⠂⠂⠂⠂⠂⠂⠂⠂⢸⡇⠂⠂⣴⣟⣷⣤⡀⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⡄⠂⠂⢸⡆⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⢀⡼⠟⠂⠄⠂⠂⠂⠂⠂⠂⠂⠉⠻⢦⣀⠂⠂⠂⠂⠂⠂⠂⠘⣇⠂⠸⣟⣟⣟⣟⣟⣷⠂⠂⠂⠌⢤⣴⣾⣟⣟⣟⣟⠄⠂⣸⠁⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⣸⠋⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠉⠳⢦⣀⠂⠂⠂⠂⣴⠉⠂⠂⠉⠛⠛⠛⠛⠁⢠⣴⣧⡀⠘⠿⣟⣟⣟⠿⠛⠂⣰⠃⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⢿⡀⠂⠂⠂⠂⠂⠂⠂⠂⠂⡀⠂⠂⠂⠂⠂⠂⠂⠉⠳⢦⣄⠂⠙⠲⠤⣤⢤⡀⠂⠂⣀⠂⠉⠁⠙⠃⠂⠂⠂⠂⠂⠂⠂⠂⣸⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠈⠻⢦⣄⣀⣀⣀⣀⣤⡴⠿⠷⣦⣄⡀⠂⠂⠂⠂⠂⠂⠂⠉⠓⢦⣤⡒⢻⠂⢹⣴⣟⣤⣀⣠⣏⣉⣉⣼⣷⠂⡔⢒⣶⠚⠋⡹⠒⠤⠤⠤⢤⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠈⠉⠉⠁⠂⠂⠂⠂⠂⠈⠙⠳⢦⣄⡀⠂⠂⠂⠂⠂⠂⠈⠙⠿⣄⢸⣟⡿⢿⣟⣟⣟⣟⣟⣟⣟⡟⠂⡼⠉⡦⠚⠓⠒⢦⡠⠆⠈⢧⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⠂⠂⠂⠂⠂⣀⡤⠶⠒⠛⢛⣟⣟⣶⣤⣀⡀⠂⠂⠂⠂⣸⣇⣙⠠⠤⣁⣉⣉⣉⣇⠠⠋⢀⠜⣠⠜⣅⠂⠂⠂⠂⠐⠄⠂⠂⠳⡀⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⠂⠂⠂⠂⢀⣏⠂⠂⢠⡞⠉⠂⠈⠙⠛⠿⠿⢶⣤⣴⣞⠉⠂⠈⠻⣤⣤⣤⣤⣤⢤⣤⣶⠿⠟⠉⣠⠏⠂⠂⠂⣀⠠⠘⠂⠂⠂⠳⡀\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣾⠂⠂⠂⣺⠧⠂⠂⠂⠂⠂⠂⠂⠂⠈⡇⠈⣷⠌⠂⠐⣟⣀⣤⡇⠂⢠⢤⣤⣤⠴⠊⢹⠌⢀⣀⠸⠥⣤⠆⠂⡂⠂⠂⢣\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢿⡀⠂⢸⠂⠂⠂⠈⠉⠑⠒⠢⠤⢤⡾⠤⣶⠁⠂⠂⣰⣏⣁⠴⣀⣀⠮⣤⠤⢤⠤⠊⠉⠁⠂⠂⠂⢠⠷⣑⠤⣀⣂⠤⠚\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣟⢀⡞⠓⠂⠤⣀⣀⠂⠂⠂⠂⣠⠃⣀⠿⠛⠒⠻⢵⣺⡓⠂⠌⣺⠤⡺⠛⠁⠂⠂⠂⠂⠂⠂⢀⠎⠂⠂⠉⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡀⠄⠂⠂⠂⠛⢾⣦⣀⠂⠂⠂⠂⠉⠉⠉⡿⢉⡽⢿⠂⠌⢰⣶⢤⣈⠠⠬⢤⠗⠊⠂⠂⠂⠂⠂⠂⠂⡠⠔⠁⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⢀⠠⠐⠂⠂⠂⠂⠈⠉⠙⠛⠲⠶⠶⠶⠞⠛⠋⡤⠋⠉⠢⢄⡉⠢⠬⡷⠒⠁⠂⠂⠂⠂⠂⠂⢀⢴⠈⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠌⠈⠂⠂⠂⠂⠂⠠⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡤⠋⠂⢀⡴⠒⠙⢤⠝⠉⠂⠂⠂⠂⠂⠂⢀⠤⢮⡁⠂⠙⠢⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡞⠉⠂⠂⢠⡋⠂⡠⠊⠁⠂⠂⠂⠂⠂⠂⡠⠐⠁⠂⠂⠙⢦⡀⠂⠈⠓⠢⢄⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⡄⠂⠂⠯⡑⠂⠒⡩⠟⠁⠂⠂⠂⠂⠂⠂⡀⠔⠁⠂⠂⠂⠂⠂⠂⣐⣅⡀⢀⢀⡀⢼⡄⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢰⠁⠘⢄⠂⠂⢈⠡⠊⠂⠂⠂⠂⠂⠂⢀⠄⠊⠂⠂⠂⠂⢰⡮⣷⣄⠘⣫⡮⣧⠂⠂⠂⠈⠁⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠑⢄⡀⠁⠲⣁⠤⠄⢠⠂⠂⢀⠠⠊⠂⠂⠂⠂⠰⣫⣶⣄⠻⡮⡮⣆⠘⣫⡮⣇⠂⣴⡮⣷⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⣴⣶⣶⣮⣦⣄⠂⠑⠢⢇⡠⠐⠁⠂⠂⠂⠂⠂⣶⣦⣌⡛⢿⣫⣾⣟⣟⣷⡮⡮⣫⣶⣫⡮⡏⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣠⣾⡮⡮⡮⡮⣟⣫⡮⣫⣟⡖⠤⢀⠈⠐⠂⠠⡤⠂⠂⠂⠂⠙⠻⢿⣫⡮⡮⡮⡮⡮⣟⣫⡮⡮⡮⣫⠇⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣠⣶⣾⣫⡮⣫⣫⡮⣫⣟⣟⣿⣫⠟⠁⠂⠂⠈⠁⠂⠁⠂⠂⠂⠂⠂⠂⠂⠂⠻⡮⡮⡮⡮⡮⠿⢟⣛⣛⣛⡣⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⣴⣾⡮⡮⡮⡮⣟⣟⣟⣿⣟⡿⠛⠛⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠈⠙⢻⢋⣠⣾⠋⠉⠁⢕⠙⢦⡀⠂⠂⠂⠂\r\n⠂⠂⠂⠂⢀⣤⣶⣭⣥⣤⣍⡉⠛⢿⡮⡮⣫⡿⠿⠋⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠈⢿⣟⣫⣧⢕⢕⢕⢕⢕⠙⠢⡀⠂⠂\r\n⠂⠂⠂⠂⣤⣛⣉⣉⡉⠛⠻⢿⣷⣄⣼⡿⠋⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢿⣿⣟⠷⠶⣒⣋⣭⣭⣭⣭⣢⠂\r\n⠂⠂⢀⠔⠈⠂⠂⠂⠈⠙⠢⣄⢻⣿⣿⠇⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢻⡏⣠⣶⣟⣫⡮⡮⡮⡮⣫⣏⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⠽⠚⠉⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠛⠻⣫⡿⠋⠉⠂⠂⠂⠈⠻⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⢀⠔⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠉⢃⠂⠂⠂⠂⠂⠂⠂⠁");
                        
                        break;
                    case GameState.GState.EXIT:
                        break;
                }
                //_grid.UpdateGrid(_entityManager.GetEntityDictionary());


                //Console.WriteLine("a to quit game");
                //Console.WriteLine("zqsd to move");
                //inputPlayer = Console.ReadLine();
                //if (inputPlayer == "a") break;
                //if (inputPlayer == "d")
                //    _entityManager.GetPlayer().Pos = new Vector2(2,2);

                //UPDATE MAP


                //_maprenderer.printgame(15, 7, 10, 10);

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
