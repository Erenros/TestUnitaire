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

        EntityManager _entityManager;
        GameState _gameState;
        public int _numberOfDeath { get; private set; }

        public bool _isPlayerTurn { get; private set; }

        Fighter sorcerer;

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
            _isPlayerTurn = true;

            sorcerer = _entityManager.GetSorcerer();
        }

        public void GameLoop()
        {
            Fighter sorcerer = _entityManager.GetSorcerer();

            Console.WriteLine(_entityManager.GetKnight().ID + " " + _entityManager.GetKnight().Name + " " + _entityManager.GetKnight().Pos + " " + _entityManager.GetKnight().Scale + " " + _entityManager.GetKnight().EntityType);
            Console.WriteLine("---------------------------------");
            Console.WriteLine(sorcerer.ID + " " + sorcerer.Name + " " + sorcerer.Pos + " " + sorcerer.Scale + " " + sorcerer.EntityType);

            sorcerer.Pos += new Vector2(1, 1);
            Console.WriteLine(sorcerer.ID + " " + sorcerer.Name + " " + sorcerer.Pos + " " + sorcerer.Scale + " " + sorcerer.EntityType);

            _entityManager.GetKnight().StatsManager.Heal(10f);

            while (_gameState._actualGameState != GameState.GState.EXIT)
            {
                switch (_gameState._actualGameState)
                {
                    case GameState.GState.MAINMENU:

                        PlayerWin();
                        Console.WriteLine(sorcerer.StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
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
            _isPlayerTurn = !_isPlayerTurn;
        }

        public void AddDeath()
        {
            _numberOfDeath++;

            if (_numberOfDeath >= EntityManager.GetInstance()._fighterOnEntityDictionary)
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
            sorcerer.SkillManager.LearnNewSkill(sorcerer, 1);
            sorcerer.SkillManager.LearnNewSkill(sorcerer, 2);
            sorcerer.SkillManager.LearnNewSkill(sorcerer, 0);
            sorcerer.SkillManager.LearnNewSkill(sorcerer, 3);
            Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
            sorcerer.SkillManager.UseSkill(sorcerer, _entityManager.GetEnnemy(), 3);
            Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));

            //_entityManager.GetSorcerer().StatsManager.Heal(10);
            //_gameState.ChangeState(GameState.GState.DUNGEON);
        }
    }
}
