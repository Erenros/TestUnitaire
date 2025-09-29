using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FF7_Temporary
{
    public enum MaxStatType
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

        private Dictionary<MaxStatType, int> _stats;
        public int GetMaxStat(MaxStatType stat) => _stats[stat];
        public void SetMaxStat(MaxStatType stat, int value) => _stats[stat] = value;


        private Dictionary<ActualStat, int> _actualStats;
        public int GetActualStat(ActualStat stat) => _actualStats[stat];
        public void SetActualStat(ActualStat stat, int value) => _actualStats[stat] = value;

        private TypeComparator TypeComparator { get; set; }


        public void TakeDamage(int damage)
        {
            _actualStats[ActualStat.ACTUAL_HP] -= damage;
        }

        public void Heal(int added)
        {
            _actualStats[ActualStat.ACTUAL_HP] += added;
        }

        public void LevelUp()
        {
            //I prefer *= 1.1f but I ratio float values
            var keys = _stats.Keys.ToList();

            for (int i = 0; i < keys.Count; i++)
            {
                _stats[(MaxStatType)i] = (int)(_stats[(MaxStatType)i] + 5);
                _actualStats[(ActualStat)i] = (int)(_actualStats[(ActualStat)i]);
            }
        }

        public void TempReduceStat()
        {   
            
        }
    }
}
