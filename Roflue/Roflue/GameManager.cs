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
using static Roflue.EntityManager;
using static System.Net.Mime.MediaTypeNames;

using GameConsole.MenusSystem;

namespace Roflue
{
    internal sealed class GameManager
    {
        public GameManager() { }

        private EntityManager _entityManager;
        private GameState _gameState;
        public int NumberOfDeath { get; private set; }

        public bool IsPlayerTurn { get; private set; }

        private Fighter _sorcerer;
        private Fighter _knight;
        private Fighter _ennemy;

        private Map _gamemap;
        private ImageParser _imageParser;
        private MapRenderer _maprenderer;
        private InputManager _inputManager;
        private MenuManager _menu;
        private Inventory _inventory;

        public Inventory GetInventoryRef() => _inventory;

        EntityManager _entityManager;
        Grid _grid;
        GameState _gameState;
        Map _gamemap;
        ImageParser _imageParser;
        MapManager _mapmanager;
        InputManager _inputManager;

        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameManager();
                }
                return _instance;
            }
        }

        public void InitGame()
        {
            _entityManager = new EntityManager();
            _gameState = new GameState();
            IsPlayerTurn = true;

            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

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

            
            _menu = new MenuManager(menuHeight: 8);
            _menu.Open();
            InitInventoryAndItems();
        }

        public void GameLoop()
        {
            List<Vector2> ennemyspawnpoints = _mapmanager.GetEnnemySpawnPoints();

            _entityManager.CreateEntity(EntityManager.entityType.ENNEMI, "b", ennemyspawnpoints[0], new Vector2(1, 1));
            //_grid = new Grid(7, 3);
            Fighter sorcerer = _entityManager.GetSorcerer();

            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", _maprenderer.GetPlayerSpawnPoint(), new Vector2(1, 1));

            string inputPlayer;
            Entity Player = _entityManager.GetPlayer();
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a",
                _maprenderer.GetPlayerSpawnPoint(), new Vector2(1, 1));

            _entityManager.GetKnight().StatsManager.Heal(10f);

            _menu?.Open();

            while (_gameState.ActualGameState != GameState.GState.EXIT)
            {
                _gameState.ChangeState(GameState.GState.DUNGEON);
                //_gameState.ChangeState(GameState.GState.FIGHT);

                _inputManager.HandleInput(_gameState.ActualGameState);

                switch (_gameState.ActualGameState)
                {
                    case GameState.GState.EXPLORATION:
                        if (_menu == null || _menu.CurrentIndex == MenuManager.IndexMenu.MAIN)
                        {
                            Vector2 playerPos = _entityManager.GetPlayer().Pos;
                            _maprenderer.printgame(playerPos.X, playerPos.Y);
                        }

                        Player.Pos += _inputManager.moveInputs;
                        if (_mapmanager.HitWall(Player.Pos))
                        {
                            Player.Pos -= _inputManager.moveInputs;
                        }
                        _mapmanager.printmap(Player.Pos.X, Player.Pos.Y);

                        // --- INPUT MENU (non bloquant) ---
                        _menu?.PumpOnce();

                        if (_menu == null || !_menu.IsOpen)
                        {
                            inputPlayer = Console.ReadLine();
                        }
                        else
                        {
                            System.Threading.Thread.Sleep(10);
                        }
                        break;

                    case GameState.GState.MENU:
                        break;

                    case GameState.GState.FIGHT:

                        Console.Clear();
                        //Console.Write("⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⡠⠤⠒⠒⠈⠉⠉⠉⠉⠉⠐⠒⠢⠤⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⢀⣤⠖⠊⠉⠉⠉⠉⠙⠲⣄⠂⠂⠂⠌⠂⠂⠂⠂⠂⠂⠂⠂⣠⠞⠉⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠙⠢⣄⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⢰⡟⠂⠂⠂⠂⠂⠂⠂⠂⠂⠸⣧⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣼⠁⠂⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠘⣆⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⢻⡇⠂⠂⠂⠂⠂⠂⠂⠂⠂⢠⡿⠂⠂⠂⠂⠂⠂⠂⠂⠂⢸⡇⠂⠂⣴⣟⣷⣤⡀⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⡄⠂⠂⢸⡆⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⢀⡼⠟⠂⠄⠂⠂⠂⠂⠂⠂⠂⠉⠻⢦⣀⠂⠂⠂⠂⠂⠂⠂⠘⣇⠂⠸⣟⣟⣟⣟⣟⣷⠂⠂⠂⠌⢤⣴⣾⣟⣟⣟⣟⠄⠂⣸⠁⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⣸⠋⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠉⠳⢦⣀⠂⠂⠂⠂⣴⠉⠂⠂⠉⠛⠛⠛⠛⠁⢠⣴⣧⡀⠘⠿⣟⣟⣟⠿⠛⠂⣰⠃⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⢿⡀⠂⠂⠂⠂⠂⠂⠂⠂⠂⡀⠂⠂⠂⠂⠂⠂⠂⠉⠳⢦⣄⠂⠙⠲⠤⣤⢤⡀⠂⠂⣀⠂⠉⠁⠙⠃⠂⠂⠂⠂⠂⠂⠂⠂⣸⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠈⠻⢦⣄⣀⣀⣀⣀⣤⡴⠿⠷⣦⣄⡀⠂⠂⠂⠂⠂⠂⠂⠉⠓⢦⣤⡒⢻⠂⢹⣴⣟⣤⣀⣠⣏⣉⣉⣼⣷⠂⡔⢒⣶⠚⠋⡹⠒⠤⠤⠤⢤⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠈⠉⠉⠁⠂⠂⠂⠂⠂⠈⠙⠳⢦⣄⡀⠂⠂⠂⠂⠂⠂⠈⠙⠿⣄⢸⣟⡿⢿⣟⣟⣟⣟⣟⣟⣟⡟⠂⡼⠉⡦⠚⠓⠒⢦⡠⠆⠈⢧⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⠂⠂⠂⠂⠂⣀⡤⠶⠒⠛⢛⣟⣟⣶⣤⣀⡀⠂⠂⠂⠂⣸⣇⣙⠠⠤⣁⣉⣉⣉⣇⠠⠋⢀⠜⣠⠜⣅⠂⠂⠂⠂⠐⠄⠂⠂⠳⡀⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⠂⠂⠂⠂⢀⣏⠂⠂⢠⡞⠉⠂⠈⠙⠛⠿⠿⢶⣤⣴⣞⠉⠂⠈⠻⣤⣤⣤⣤⣤⢤⣤⣶⠿⠟⠉⣠⠏⠂⠂⠂⣀⠠⠘⠂⠂⠂⠳⡀\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣾⠂⠂⠂⣺⠧⠂⠂⠂⠂⠂⠂⠂⠂⠈⡇⠈⣷⠌⠂⠐⣟⣀⣤⡇⠂⢠⢤⣤⣤⠴⠊⢹⠌⢀⣀⠸⠥⣤⠆⠂⡂⠂⠂⢣\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢿⡀⠂⢸⠂⠂⠂⠈⠉⠑⠒⠢⠤⢤⡾⠤⣶⠁⠂⠂⣰⣏⣁⠴⣀⣀⠮⣤⠤⢤⠤⠊⠉⠁⠂⠂⠂⢠⠷⣑⠤⣀⣂⠤⠚\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣟⢀⡞⠓⠂⠤⣀⣀⠂⠂⠂⠂⣠⠃⣀⠿⠛⠒⠻⢵⣺⡓⠂⠌⣺⠤⡺⠛⠁⠂⠂⠂⠂⠂⠂⢀⠎⠂⠂⠉⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡀⠄⠂⠂⠂⠛⢾⣦⣀⠂⠂⠂⠂⠉⠉⠉⡿⢉⡽⢿⠂⠌⢰⣶⢤⣈⠠⠬⢤⠗⠊⠂⠂⠂⠂⠂⠂⠂⡠⠔⠁⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⢀⠠⠐⠂⠂⠂⠂⠈⠉⠙⠛⠲⠶⠶⠶⠞⠛⠋⡤⠋⠉⠢⢄⡉⠢⠬⡷⠒⠁⠂⠂⠂⠂⠂⠂⢀⢴⠈⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠌⠈⠂⠂⠂⠂⠂⠠⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡤⠋⠂⢀⡴⠒⠙⢤⠝⠉⠂⠂⠂⠂⠂⠂⢀⠤⢮⡁⠂⠙⠢⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡞⠉⠂⠂⢠⡋⠂⡠⠊⠁⠂⠂⠂⠂⠂⠂⡠⠐⠁⠂⠂⠙⢦⡀⠂⠈⠓⠢⢄⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⡄⠂⠂⠯⡑⠂⠒⡩⠟⠁⠂⠂⠂⠂⠂⠂⡀⠔⠁⠂⠂⠂⠂⠂⠂⣐⣅⡀⢀⢀⡀⢼⡄⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢰⠁⠘⢄⠂⠂⢈⠡⠊⠂⠂⠂⠂⠂⠂⢀⠄⠊⠂⠂⠂⠂⢰⡮⣷⣄⠘⣫⡮⣧⠂⠂⠂⠈⠁⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠑⢄⡀⠁⠲⣁⠤⠄⢠⠂⠂⢀⠠⠊⠂⠂⠂⠂⠰⣫⣶⣄⠻⡮⡮⣆⠘⣫⡮⣇⠂⣴⡮⣷⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⣴⣶⣶⣮⣦⣄⠂⠑⠢⢇⡠⠐⠁⠂⠂⠂⠂⠂⣶⣦⣌⡛⢿⣫⣾⣟⣟⣷⡮⡮⣫⣶⣫⡮⡏⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣠⣾⡮⡮⡮⡮⣟⣫⡮⣫⣟⡖⠤⢀⠈⠐⠂⠠⡤⠂⠂⠂⠂⠙⠻⢿⣫⡮⡮⡮⡮⡮⣟⣫⡮⡮⡮⣫⠇⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣠⣶⣾⣫⡮⣫⣫⡮⣫⣟⣟⣿⣫⠟⠁⠂⠂⠈⠁⠂⠁⠂⠂⠂⠂⠂⠂⠂⠂⠻⡮⡮⡮⡮⡮⠿⢟⣛⣛⣛⡣⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⣴⣾⡮⡮⡮⡮⣟⣟⣟⣿⣟⡿⠛⠛⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠈⠙⢻⢋⣠⣾⠋⠉⠁⢕⠙⢦⡀⠂⠂⠂⠂\r\n⠂⠂⠂⠂⢀⣤⣶⣭⣥⣤⣍⡉⠛⢿⡮⡮⣫⡿⠿⠋⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠈⢿⣟⣫⣧⢕⢕⢕⢕⢕⠙⠢⡀⠂⠂\r\n⠂⠂⠂⠂⣤⣛⣉⣉⡉⠛⠻⢿⣷⣄⣼⡿⠋⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢿⣿⣟⠷⠶⣒⣋⣭⣭⣭⣭⣢⠂\r\n⠂⠂⢀⠔⠈⠂⠂⠂⠈⠙⠢⣄⢻⣿⣿⠇⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢻⡏⣠⣶⣟⣫⡮⡮⡮⡮⣫⣏⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⠽⠚⠉⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠛⠻⣫⡿⠋⠉⠂⠂⠂⠈⠻⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⢀⠔⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠉⢃⠂⠂⠂⠂⠂⠂⠂⠁");
                        
                        break;
                }
                _menu?.PumpOnce();

                if (_menu != null && _menu.IsOpen)
                {
                    if (_menu.CurrentIndex == MenuManager.IndexMenu.MAIN &&
                        _gameState.ActualGameState != GameState.GState.EXPLORATION)
                    {
                        _gameState.ChangeState(GameState.GState.EXPLORATION);
                    }
                    else if (_menu.CurrentIndex != MenuManager.IndexMenu.MAIN &&
                             _gameState.ActualGameState != GameState.GState.MENU)
                    {
                        _gameState.ChangeState(GameState.GState.MENU);
                    }
                }
                else
                {
                    if (_gameState.ActualGameState == GameState.GState.MENU)
                        _gameState.ChangeState(GameState.GState.EXPLORATION);
                }

                if (_menu == null || !_menu.IsOpen)
                {
                    string inputPlayer = Console.ReadLine();
                    if (_gameState.ActualGameState == GameState.GState.EXPLORATION)
                    {
                        //input exploration
                    }
                    else if (_gameState.ActualGameState == GameState.GState.FIGHT)
                    {
                        //input fight
                    }
                }
                else
                {
                    System.Threading.Thread.Sleep(10);
                }
            }
        }


        public void FinishTurn()
        {
            IsPlayerTurn = !IsPlayerTurn;
        }

        public void AddDeath()
        {
            NumberOfDeath++;

            if (NumberOfDeath >= EntityManager.GetInstance().FighterOnEntityDictionary)
                GameOver();
        }

        public void QuitGame()
        {
            _gameState.ChangeState(GameState.GState.EXIT);
        }

        public void GameOver()
        {
            _gameState.ChangeState(GameState.GState.EXPLORATION);
            _menu?.Open();
        }


        public void PlayerWin()
        {
            //_entityManager.GetSorcerer().StatsManager.AddStat(ActualStat.ACTUAL_HP, 10);
            //_entityManager.GetSorcerer().StatsManager.LevelUp();

            //sorcerer.SkillManager.UseSkill(sorcerer, _entityManager.GetEnnemy(), 0);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 1);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 2);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 3);
            //Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
            //_sorcerer.SkillManager.UseSkill(_sorcerer, _entityManager.GetEnnemy(), 3);
            //Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));

            //_entityManager.GetSorcerer().StatsManager.Heal(10);
            //_gameState.ChangeState(GameState.GState.DUNGEON);
        }

        private void InitInventoryAndItems()
        {
            _inventory = new Inventory();

            var allItems = new List<Item>
            {
                new Item(
                    id: 100,
                    name: "Potion de Soin",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.BONUS,
                    description: "Récupère 20 HP"
                ),
                new Item(
                    id: 101,
                    name: "Potion de Force",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.BONUS,
                    description: "Gagne 20 de Force"
                ),
                new Item(
                    id: 102,
                    name: "Potion de Ralentissement",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.MALUS,
                    description: "Perd 20 Vitesse (ennemis)"
                ),
                new Item(
                    id: 103,
                    name: "Artefact Maudit",
                    pos: new Vector2(0, 0),
                    valeur: 0,
                    type: ItemUsageType.CONSOMMABLE,
                    description: "Met les HP de l’adversaire à 0"
                ),
                new Item(
                    id: 104,
                    name: "Clef en Fer",
                    pos: new Vector2(0, 0),
                    valeur: 0,
                    type: ItemUsageType.RESSOURCE,
                    description: "Ouvre une porte"
                ),
            };

            _inventory.RegisterAllItems(allItems);

            _inventory.RestoreQuantitiesByName(new Dictionary<string, int>
            {
                ["Potion de Soin"] = 20,
                ["Potion de Force"] = 5,
                ["Potion de Ralentissement"] = 5,
                ["Artefact Maudit"] = 1,
                ["Clef en Fer"] = 3,
            });
        }

        public void ResetGame()
        {
            IsPlayerTurn = true;

            _entityManager = new EntityManager();
            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            var spawn = _maprenderer.GetPlayerSpawnPoint();
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", spawn, new Vector2(1, 1));


            InitInventoryAndItems();

            _gameState = new GameState();
            _menu?.SwitchMenu(MenuManager.IndexMenu.MAIN);
            _menu?.Open();

            Console.Clear();
        }

    }
}
