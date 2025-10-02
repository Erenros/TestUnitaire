using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;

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
        }

        public void GameLoop()
        {
            Fighter sorcerer = _entityManager.GetSorcerer();

            Console.WriteLine(_knight.ID + " " + _knight.Name + " " + _knight.Pos + " " + _knight.Scale + " " + _knight.EntityType);
            Console.WriteLine("---------------------------------");
            Console.WriteLine(_sorcerer.ID + " " + _sorcerer.Name + " " + _sorcerer.Pos + " " + _sorcerer.Scale + " " + _sorcerer.EntityType);

            sorcerer.Pos += new Vector2(1, 1);
            Console.WriteLine(_sorcerer.ID + " " + _sorcerer.Name + " " + _sorcerer.Pos + " " + _sorcerer.Scale + " " + _sorcerer.EntityType);

            _entityManager.GetKnight().StatsManager.Heal(10f);

            while (_gameState.ActualGameState != GameState.GState.EXIT)
            {
                switch (_gameState.ActualGameState)
                {
                    case GameState.GState.MAINMENU:

                        PlayerWin();
                        Console.WriteLine(_sorcerer.StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
                        FinishTurn();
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

                Console.ReadLine();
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
            _gameState.ChangeState(GameState.GState.MAINMENU);
        }

        public void PlayerWin()
        {
            //_entityManager.GetSorcerer().StatsManager.AddStat(ActualStat.ACTUAL_HP, 10);
            //_entityManager.GetSorcerer().StatsManager.LevelUp();

            //sorcerer.SkillManager.UseSkill(sorcerer, _entityManager.GetEnnemy(), 0);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 1);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 2);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 3);
            Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
            _sorcerer.SkillManager.UseSkill(_sorcerer, _entityManager.GetEnnemy(), 3);
            Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));

            //_entityManager.GetSorcerer().StatsManager.Heal(10);
            //_gameState.ChangeState(GameState.GState.DUNGEON);
        }
    }
}
