using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FF7_Temporary
{
    public enum StatType
    {
        HP,
        MP,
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
        ACTUAL_MP,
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
            _stats = new();
        }

        private Dictionary<StatType, int> _stats;
        public int GetStat(StatType stat) => _stats[stat];
        public void SetStat(StatType stat, int value) => _stats[stat] = value;


        private Dictionary<StatType, int> _actualStats;
        public int GetActualStat(StatType stat) => _actualStats[stat];
        public void SetActualStat(StatType stat, int value) => _actualStats[stat] = value;

        private TypeComparator TypeComparator { get; set; }


        public void TakeDamage(int damage)
        {
            _actualStats[StatType.HP] -= damage;
        }

        public void Heal(int added)
        {
            _actualStats[StatType.HP] += added;
        }

        public void LevelUp()
        {
            //I prefer *= 1.1f but I ratio float values
            var keys = _stats.Keys.ToList();
            foreach (var stat in keys)
            {
                _stats[stat] = (int)(_stats[stat] + 5);
                _actualStats[stat] = _stats[stat];
            }
        }

        public void TempReduceStat()
        {
        
        }
    }
}
