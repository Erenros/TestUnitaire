using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Roflue
{
    public enum MaxStatType
    {
        HP,
        MANA,
        ATTACK,
        DEFENSE,
        SPEED,
        ACCURACY,
        CRIT,
        CRITDAMAGE,
        XP
    }

    public enum ActualStat
    {
        ACTUAL_HP,
        ACTUAL_MANA,
        ACTUAL_ATTACK,
        ACTUAL_DEFENSE,
        ACTUAL_SPEED,
        ACTUAL_ACCURACY,
        ACTUAL_CRIT,
        ACTUAL_CRITDAMAGE,
        ACTUAL_XP
    }
    internal class StatsManager
    {
        public StatsManager() 
        {
            _maxStats = new();
            _actualStats = new();
        }

        private Dictionary<MaxStatType, int> _maxStats;
        public int GetMaxStat(MaxStatType stat) => _maxStats[stat];
        public void SetMaxStat(MaxStatType stat, int value) => _maxStats[stat] = value;


        private Dictionary<ActualStat, int> _actualStats;
        public int GetActualStat(ActualStat stat) => _actualStats[stat];
        public void SetActualStat(ActualStat stat, int value) => _actualStats[stat] = value;

        private TypeComparator TypeComparator { get;}


        public void TakeDamage(int damage)
        {
            if (damage <= 0) throw new ArgumentOutOfRangeException("Null damage or negatif damage isn't allowed here", nameof(damage));

            if (damage > _maxStats[MaxStatType.HP]) damage = _maxStats[MaxStatType.HP];

            _actualStats[ActualStat.ACTUAL_HP] -= damage;

            if (_actualStats[ActualStat.ACTUAL_HP] <= 0)
            {
                GameManager.Instance.AddDeath();
            }
        }

        public void Heal(int added)
        {
            _actualStats[ActualStat.ACTUAL_HP] += added;
        }

        public void LevelUp()
        {
            //I prefer *= 1.1f but I ratio float values
            var keys = _maxStats.Keys.ToList();

            for (int i = 0; i < keys.Count; i++)
            {
                _maxStats[(MaxStatType)i] = (int)(_maxStats[(MaxStatType)i] + 5);
                _actualStats[(ActualStat)i] = (int)(_actualStats[(ActualStat)i]);
            }
        }

        public void AddStat(int added)
        {
            _actualStats[(ActualStat)added] += added;
        }

    }
}
