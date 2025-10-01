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
        public StatsManager(EntityManager.entityType entType) 
        {
            _maxStats = new Dictionary<MaxStatType, float>();
            _actualStats = new Dictionary<ActualStat, float>();

            InitStatByEntityType(entType);
        }

        private Dictionary<MaxStatType, float> _maxStats;
        public float GetMaxStat(MaxStatType stat) => _maxStats[stat];
        public void SetMaxStat(MaxStatType stat, float value) => _maxStats[stat] = value;


        private Dictionary<ActualStat, float> _actualStats;
        public float GetActualStat(ActualStat stat) => _actualStats[stat];
        public void SetActualStat(ActualStat stat, float value) => _actualStats[stat] = value;

        private TypeComparator TypeComparator { get;}

        public void InitStatByEntityType(EntityManager.entityType entType)
        {
            if (entType == EntityManager.entityType.SORCERER)
            {
                _maxStats[MaxStatType.HP] = 100;
                _maxStats[MaxStatType.MANA] = 100;
                _maxStats[MaxStatType.ATTACK] = 100;
                _maxStats[MaxStatType.DEFENSE] = 100;
                _maxStats[MaxStatType.SPEED] = 100;
                _maxStats[MaxStatType.ACCURACY] = 100;
                _maxStats[MaxStatType.CRIT] = 100;
                _maxStats[MaxStatType.CRITDAMAGE] = 100;
                _maxStats[MaxStatType.XP] = 100;

                _actualStats = Enum.GetValues(typeof(ActualStat)).Cast<ActualStat>().ToDictionary(stat => stat, stat => _maxStats[(MaxStatType)stat]);
            }
        }

        public void TakeDamage(float damage)
        {
            if (damage <= 0) throw new ArgumentOutOfRangeException("Null damage or negatif damage isn't allowed here", nameof(damage));

            if (damage > _maxStats[MaxStatType.HP]) damage = _maxStats[MaxStatType.HP];

            _actualStats[ActualStat.ACTUAL_HP] -= damage;

            if (_actualStats[ActualStat.ACTUAL_HP] <= 0)
            {
                GameManager.Instance.AddDeath();
            }
        }

        public void Heal(float added)
        {
            _actualStats[ActualStat.ACTUAL_HP] += added;
        }

        public void LevelUp()
        {
            //I prefer *= 1.1f but I ratio float values
            var keys = _maxStats.Keys.ToList();

            for (float i = 0; i < keys.Count; i++)
            {
                _maxStats[(MaxStatType)i] = (float)(_maxStats[(MaxStatType)i] + 5);
                _actualStats[(ActualStat)i] = (float)(_actualStats[(ActualStat)i]);
            }
        }

        public void AddStat(ActualStat actualStatType, float added)
        {
            _actualStats[actualStatType] += added;
        }

    }
}
