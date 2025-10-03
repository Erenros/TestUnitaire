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
using Pastel;
using System.Drawing;

namespace Roflue
{
    internal sealed class GameManager
    {
        public GameManager() { }

        private EntityManager _entityManager;
        private GameState _gameState;
        public int NumberOfDeath { get; private set; }

        public bool IsPlayerTurn { get; private set; }
        public bool IsFightStarted { get; private set; }


        private int _windowWidth;
        private int _windowHeight;

        private Entity _player;

        private Fighter _sorcerer;
        private Fighter _knight;
        private Fighter _ennemy;
        private Fighter _activeFighter;

        private Map _gamemap;
        private ImageParser _imageParser;
        private MapManager _mapmanager;
        private InputManager _inputManager;
        private MenuManager _menuManager;
        private Inventory _inventory;
        private MusicManager _musicManager;


        public Inventory GetInventoryRef() => _inventory;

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

        public void InitGame(bool testing)
        {
            _entityManager = EntityManager.GetInstance();
            _gameState = new GameState();
            _inventory = new Inventory();

            IsPlayerTurn = true;

            _sorcerer = _entityManager.GetSorcerer();

            //Exemple, test pour voir si les skills sont bien appris
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 1);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 3);


            _knight = _entityManager.GetKnight();
            _knight.SkillManager.LearnNewSkill(_knight, 2);

            _activeFighter = _sorcerer;

            _ennemy = _entityManager.GetEnnemy();
            _ennemy.SkillManager.LearnNewSkill(_ennemy, 4);
            _ennemy.SkillManager.LearnNewSkill(_ennemy, 5);
            _ennemy.SkillManager.LearnNewSkill(_ennemy, 6);
            _ennemy.SkillManager.LearnNewSkill(_ennemy, 7);
            _ennemy.SkillManager.LearnNewSkill(_ennemy, 8);
            _ennemy.SkillManager.LearnNewSkill(_ennemy, 9);


            _imageParser = new ImageParser();
            _inputManager = new InputManager();

            //_musicManager = new MusicManager();

            NumberOfDeath = 0;

            System.Console.OutputEncoding = System.Text.Encoding.UTF8;

            _gamemap = null;

            if (!testing)
            {
                _gamemap = _imageParser.Parse(@"\..\..\..\Src\MapTest.png");

                _windowWidth = 59;
                _windowHeight = 33;

                _mapmanager = new MapManager(_windowWidth, _windowHeight, _gamemap, _windowWidth / 4, _windowHeight / 2);
                Console.SetWindowSize(_windowWidth, _windowHeight);
                Console.SetBufferSize(_windowWidth, _windowHeight);


                Console.CursorVisible = false;

                _menuManager = new MenuManager(menuHeight: 8);
                _menuManager.Open(MenuManager.IndexMenu.MAIN);



                List<Vector2> ennemyspawnpoints = _mapmanager.GetEnnemySpawnPoints();
                _entityManager.GetEnnemy().Pos = ennemyspawnpoints[0];

                _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", _mapmanager.GetPlayerSpawnPoint(), new Vector2(1, 1));

                _gameState.ChangeState(GameState.GState.EXPLORATION);
            }

            
        }

        public void GameLoop()
        {
            string inputplayer;
            _player = _entityManager.GetPlayer();
            Entity Ennemy = _entityManager.GetEnnemy();

            while (_gameState.ActualGameState != GameState.GState.EXIT)
            {

                _inputManager.HandleInput(_gameState.ActualGameState, _menuManager);

                //_musicManager.LoopMusic();
                if (_menuManager != null && _menuManager.IsOpen)
                {
                    if (IsFightStarted && _menuManager.CurrentIndex == MenuManager.IndexMenu.MAIN)
                    {
                        _menuManager?.Close();
                        _gameState.ChangeState(GameState.GState.FIGHT);

                    }
                    else if (_menuManager.CurrentIndex == MenuManager.IndexMenu.MAIN && _gameState.ActualGameState != GameState.GState.EXPLORATION && _gameState.ActualGameState != GameState.GState.FIGHT)
                    {
                        _gameState.ChangeState(GameState.GState.EXPLORATION);
                    }
                    else if (_menuManager.CurrentIndex != MenuManager.IndexMenu.MAIN && _gameState.ActualGameState != GameState.GState.MENU)
                    {
                        _gameState.ChangeState(GameState.GState.MENU);
                    }
                }


                switch (_gameState.ActualGameState)
                {
                    case GameState.GState.EXPLORATION:

                        _player.Pos += _inputManager.moveInputs;
                        Ennemy.Pos = _entityManager.GetEnnemy().Pos; //Update ennmy pos
                        if (_mapmanager.HitWall(_player.Pos))
                        {
                            _player.Pos -= _inputManager.moveInputs;
                        }
                        if(Ennemy.IsActive && _player.Pos == Ennemy.Pos)
                        {
                            _gameState.ChangeState(GameState.GState.FIGHT);
                            break;
                        }
                        _mapmanager.printmap(_player.Pos, Ennemy.Pos, Ennemy.IsActive);

                        break;

                    case GameState.GState.MENU:
                        break;

                    case GameState.GState.FIGHT:

                        if (!IsFightStarted)
                        {
                            _menuManager?.Close();
                            IsFightStarted = StartFight();
                        }

                        if (IsPlayerTurn)
                        {
                            switch (_inputManager.FightKey)
                            {
                                case 1:
                                    if (_activeFighter.ListLearnedSkill.Count > 0)
                                    {
                                        FinishTurn();
                                        _activeFighter.SkillManager.UseSkill(_activeFighter, _ennemy, 0);
                                    }
                                    break;

                                case 2:
                                    if (_activeFighter.ListLearnedSkill.Count > 1)
                                    {
                                        FinishTurn();
                                        _activeFighter.SkillManager.UseSkill(_activeFighter, _ennemy, 1);
                                    }
                                    break;

                                case 3:
                                    if (_activeFighter.ListLearnedSkill.Count > 2)
                                    {
                                        FinishTurn();
                                        _activeFighter.SkillManager.UseSkill(_activeFighter, _ennemy, 2);
                                    }
                                    break;

                                case 4:
                                    if (_activeFighter.ListLearnedSkill.Count > 3)
                                    {
                                        FinishTurn();
                                        _activeFighter.SkillManager.UseSkill(_activeFighter, _ennemy, 3);
                                    }
                                    break;

                                case 5:
                                    SwitchCharacters();
                                    break;

                                case 6:
                                    FinishTurn();
                                    _menuManager.Open(MenuManager.IndexMenu.INVENTORY);
                                    break;

                                case 7:
                                    FleeFight();
                                    break;

                                default:
                                    break;
                            }
                        }

                        else
                        {
                            FinishTurn();
                            _ennemy.SkillManager.EnnemyUseSkill(_ennemy, _activeFighter);
                        }

                        break;
                }

            }
        }


        public void FinishTurn()
        {
            IsPlayerTurn = !IsPlayerTurn;
            DrawFight(23);
        }

        public void AddDeath()
        {
            NumberOfDeath++;
            SwitchCharacters();

            if (NumberOfDeath >= _entityManager.FighterOnEntityDictionary)
            {
                _player.Pos = _mapmanager.GetPlayerSpawnPoint();

                _mapmanager.Player = "><";//cest juste pour le fun dsl

                Console.Clear();
                _menuManager?.Open(MenuManager.IndexMenu.MAIN);
                GameOver();
            }
                
        }

        public void QuitGame()
        {
            _gameState.ChangeState(GameState.GState.EXIT);
        }

        public void GameOver()
        {
            Console.Clear();
            IsFightStarted = false;
            _gameState.ChangeState(GameState.GState.EXPLORATION);
            _menuManager?.Open(MenuManager.IndexMenu.MAIN);
        }


        public void playerWin()
        {
            _entityManager.GetSorcerer().StatsManager.AddStat(ActualStat.ACTUAL_HP, 10);
            _entityManager.GetSorcerer().StatsManager.LevelUp();

            //sorcerer.SkillManager.UseSkill(sorcerer, _entityManager.GetEnnemy(), 0);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 1);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 2);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 3);
            //Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
            //_sorcerer.SkillManager.UseSkill(_sorcerer, _entityManager.GetEnnemy(), 3);
            //Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));

            //_entityManager.GetSorcerer().StatsManager.Heal(10);

            _player.Pos += new Vector2(-1,0);
            Console.Clear();
            IsFightStarted = false;
            _ennemy.Deactivate();
            _gameState.ChangeState(GameState.GState.EXPLORATION);
            _menuManager?.Open(MenuManager.IndexMenu.MAIN);
        }



        public void ResetGame()
        {
            _entityManager = EntityManager.GetInstance();

            var spawn = _mapmanager.GetPlayerSpawnPoint();
            var player = _entityManager.GetPlayer();
            if (player == null)
            {
                _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "player", spawn, new Vector2(1, 1));
            }
            else
            {
                player.Pos = spawn;
                player.Scale = new Vector2(1, 1);
            }

            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            if (_sorcerer != null)
            {
                _sorcerer.StatsManager.InitStatByEntityType(EntityManager.entityType.SORCERER);
                _sorcerer.ListLearnedSkill.Clear();
                _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            }
            if (_knight != null)
            {
                _knight.StatsManager.InitStatByEntityType(EntityManager.entityType.KNIGHT);
                _knight.ListLearnedSkill.Clear();

            }
            if (_ennemy != null)
            {
                _ennemy.StatsManager.InitStatByEntityType(EntityManager.entityType.ENNEMY);
                _ennemy.ListLearnedSkill.Clear();

                _ennemy.Activate();

                var enemySpawns = _mapmanager.GetEnnemySpawnPoints();
                if (enemySpawns != null && enemySpawns.Count > 0)
                    _ennemy.Pos = enemySpawns[0];
                _ennemy.Scale = new Vector2(1, 1);

            }

            _inventory.InitInventoryAndItems();

            _gameState = new GameState();
            IsPlayerTurn = true;

            _menuManager?.SwitchMenu(MenuManager.IndexMenu.MAIN);
            _menuManager?.Open(MenuManager.IndexMenu.MAIN);

            Console.Clear();
        }


        private bool StartFight()
        {
            //  DRAW  //
            DrawFight(0);



            return true;
        }

        private void DrawFight(int startanim) // 21 for redraw with no anim
        {
            for (int i = startanim; i < _windowHeight - 9; i++)
            {
                Console.Clear();
                Console.SetCursorPosition(0, i);
                Console.Write("╔═════════════════════════════════════════════════════════╗\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n║                                                         ║\r\n╚═════════════════════════════════════════════════════════╝");

                List<Skill> skilllearned = _activeFighter.ListLearnedSkill;

                if (skilllearned.Count > 0)
                {
                    Console.SetCursorPosition(1, i + 3);
                    Console.Write("╔════════════════════╗");
                    Console.SetCursorPosition(1, i + 4);
                    string temp = "║1:" + PrettySkillName(skilllearned[0].Name.ToString());
                    Console.Write(temp + (new string(' ' , 21 - temp.Length) + "║"));
                    Console.SetCursorPosition(1, i + 5);
                    Console.Write("╚════════════════════╝");

                }

                if (skilllearned.Count > 1)
                {
                    Console.SetCursorPosition(1, i + 6);
                    Console.Write("╔════════════════════╗");
                    Console.SetCursorPosition(1, i + 7);
                    string temp = "║2:" + PrettySkillName(skilllearned[1].Name.ToString());
                    Console.Write(temp + (new string(' ', 21 - temp.Length) + "║"));
                    Console.SetCursorPosition(1, i + 8);
                    Console.Write("╚════════════════════╝");
                }

                if (skilllearned.Count > 2)
                {
                    Console.SetCursorPosition(24, i + 3);
                    Console.Write("╔════════════════════╗");
                    Console.SetCursorPosition(24, i + 4);
                    string temp = "║3:" + PrettySkillName(skilllearned[2].Name.ToString());
                    Console.Write(temp + (new string(' ', 21 - temp.Length) + "║"));
                    Console.SetCursorPosition(24, i + 5);
                    Console.Write("╚════════════════════╝");
                }

                if (skilllearned.Count > 3)
                {
                    Console.SetCursorPosition(24, i + 6);
                    Console.Write("╔════════════════════╗");
                    Console.SetCursorPosition(24, i + 7);
                    string temp = "║4:" + PrettySkillName(skilllearned[3].Name.ToString());
                    Console.Write(temp + (new string(' ', 21 - temp.Length) + "║"));
                    Console.SetCursorPosition(24, i + 8);
                    Console.Write("╚════════════════════╝");
                }


                Console.SetCursorPosition(47, i);
                Console.Write("╔═════════╗");
                Console.SetCursorPosition(47, i+1);
                Console.Write("║5:SWITCH ║");
                Console.SetCursorPosition(47, i+2);
                Console.Write("╚═════════╝");
                Console.SetCursorPosition(47, i+3);
                Console.Write("╔═════════╗");
                Console.SetCursorPosition(47, i + 4);
                Console.Write("║6:OBJECTS║");
                Console.SetCursorPosition(47, i + 5);
                Console.Write("╚═════════╝");
                Console.SetCursorPosition(47, i+6);
                Console.Write("╔═════════╗");
                Console.SetCursorPosition(47, i + 7);
                Console.Write("║7:FLEE(L)║");
                Console.SetCursorPosition(47, i + 8);
                Console.Write("╚═════════╝");

                float RATIO = _activeFighter.StatsManager.GetActualStat(ActualStat.ACTUAL_HP) / _activeFighter.StatsManager.GetMaxStat(MaxStatType.HP);
                if(RATIO > 0)
                {
                    Console.SetCursorPosition(2, i + 1);
                    Console.Write((new string(' ', (int)(20 * RATIO))).PastelBg(Color.FromArgb(0, 255, 0)) + (new string(' ', 20 - (int)(20 * RATIO))).PastelBg(Color.FromArgb(255, 0, 0)));
                }
                

                Console.SetCursorPosition(25, i + 1);
                Console.Write("                    ".PastelBg(Color.FromArgb(0,255,255)));

                Console.SetCursorPosition(3, 20);

                if(i > 21)
                {
                    float RATIOEnnemy = _ennemy.StatsManager.GetActualStat(ActualStat.ACTUAL_HP) / _ennemy.StatsManager.GetMaxStat(MaxStatType.HP);
                    if (RATIOEnnemy > 0)
                    {
                        Console.SetCursorPosition(35, i - 20);
                        Console.Write((new string(' ', (int)(20 * RATIOEnnemy))).PastelBg(Color.FromArgb(0, 255, 0)) + (new string(' ', 20 - (int)(20 * RATIOEnnemy))).PastelBg(Color.FromArgb(255, 0, 0)));
                    }
                }

                Thread.Sleep(25);
            }
        }

        private void SwitchCharacters()
        {
            if (_activeFighter.Name == "cheval lier")
            {
                _knight = _activeFighter;
                _activeFighter = _sorcerer;

                FinishTurn();
            }
            else if (_activeFighter.Name == "magichien")
            {
                _sorcerer = _activeFighter;
                _activeFighter = _knight;

                FinishTurn();
            }
        }

        private static string PrettySkillName(string raw)
        {
            return raw.Replace('_', ' ');
        }

        public GameState GetGameState()
        {
            return _gameState;
        }

        private void FleeFight()
        {
            if (_ennemy == null)
            {
                IsFightStarted = false;
                _gameState.ChangeState(GameState.GState.EXPLORATION);
                _menuManager?.Open(MenuManager.IndexMenu.MAIN);
                Console.Clear();
                return;
            }
            var es = _ennemy.StatsManager;
            es.SetActualStat(ActualStat.ACTUAL_HP, es.GetMaxStat(MaxStatType.HP));
            es.SetActualStat(ActualStat.ACTUAL_MANA, es.GetMaxStat(MaxStatType.MANA));
            _ennemy.Activate();

            _player.Pos += new Vector2(-1, 0);

            IsFightStarted = false;
            _gameState.ChangeState(GameState.GState.EXPLORATION);

            Console.Clear();
            _menuManager?.Open(MenuManager.IndexMenu.MAIN);
        }

    }
}
