using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.GameState;

namespace FF7_Temporary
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

        private int noDamagedMultiplier = 0;
        //private int resistMultiplier = 0.5f;
        private int _neutralMultiplier = 1;
        private int _effectiveMultiplier = 2;
        private int _ultraEffectiveMultiplier = 3;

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

        public int GetMultiplierByCompareType(ElementType skillType, ElementType targetType)
        {
            switch (_typeComparator[(int)skillType, (int)targetType])
            {
                case DamageState.NODAMAGED:
                    return noDamagedMultiplier;

                case DamageState.RESISTED:
                    return _effectiveMultiplier;

                //case DamageState.resistMultiplier:
                //    return _neutralMultiplier;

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
