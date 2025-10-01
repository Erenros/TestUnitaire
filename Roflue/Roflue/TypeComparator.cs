using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Roflue.GameState;

namespace Roflue
{
    public enum DamageState
    {
        ULTRAEFFECTIVE,
        EFFECTIVE,
        NEUTRAL,
        RESISTED,
        NODAMAGED
    }

    public enum ElementType
    {
        FIRE,
        GRASS,
        GROUND,
        ELECTRIC,
        WATER
    }

    internal class TypeComparator
    {
        public TypeComparator() { }

        private float _noDamagedMultiplier = 0f;
        private float _resistMultiplier = 0.5f;
        private float _neutralMultiplier = 1f;
        private float _effectiveMultiplier = 2f;
        private float _ultraEffectiveMultiplier = 3f;

        // for resistMultiplier, need float so damage is float and HP too...

        private readonly DamageState[,] _typeComparator =
        {
                   // To: FIRE,                   GRASS,                     GROUND,                   ELECTRIC,                WATER
    /* From FIRE */     { DamageState.NEUTRAL,    DamageState.EFFECTIVE,     DamageState.NEUTRAL,      DamageState.NEUTRAL,     DamageState.RESISTED  },
    /* From GRASS */    { DamageState.RESISTED,   DamageState.NEUTRAL,       DamageState.EFFECTIVE,    DamageState.NEUTRAL,     DamageState.NEUTRAL  },
    /* From GROUND */   { DamageState.NEUTRAL,    DamageState.RESISTED,      DamageState.NEUTRAL,      DamageState.EFFECTIVE,   DamageState.NEUTRAL  },
    /* From ELECTRIC */ { DamageState.NEUTRAL,    DamageState.NEUTRAL,       DamageState.RESISTED,     DamageState.NEUTRAL,     DamageState.EFFECTIVE  },
    /* From WATER */    { DamageState.EFFECTIVE,  DamageState.NEUTRAL,       DamageState.NEUTRAL,      DamageState.RESISTED,    DamageState.NEUTRAL  }

        };

        public float GetMultiplierByCompareType(ElementType skillType, ElementType targetType)
        {
            switch (_typeComparator[(int)skillType, (int)targetType])
            {
                case DamageState.NODAMAGED:
                    return _noDamagedMultiplier;

                case DamageState.RESISTED:
                    return _resistMultiplier;

                case DamageState.NEUTRAL:
                    return _neutralMultiplier;

                case DamageState.EFFECTIVE:
                    return _effectiveMultiplier;

                case DamageState.ULTRAEFFECTIVE:
                    return _ultraEffectiveMultiplier;

                default:
                    return 1;
            }
        }
    }
}
