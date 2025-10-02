using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using static Roflue.GameState;

namespace Roflue
{
    public enum EfficacityState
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

        private readonly EfficacityState[,] _typeComparator =
        {
                   // To: FIRE,                       GRASS,                         GROUND,                       ELECTRIC,                    WATER
    /* From FIRE */     { EfficacityState.NEUTRAL,    EfficacityState.EFFECTIVE,     EfficacityState.NEUTRAL,      EfficacityState.NEUTRAL,     EfficacityState.RESISTED,  },
    /* From GRASS */    { EfficacityState.RESISTED,   EfficacityState.NEUTRAL,       EfficacityState.EFFECTIVE,    EfficacityState.NEUTRAL,     EfficacityState.NEUTRAL  },
    /* From GROUND */   { EfficacityState.NEUTRAL,    EfficacityState.RESISTED,      EfficacityState.NEUTRAL,      EfficacityState.EFFECTIVE,   EfficacityState.NEUTRAL  },
    /* From ELECTRIC */ { EfficacityState.NEUTRAL,    EfficacityState.NEUTRAL,       EfficacityState.RESISTED,     EfficacityState.NEUTRAL,     EfficacityState.EFFECTIVE  },
    /* From WATER */    { EfficacityState.EFFECTIVE,  EfficacityState.NEUTRAL,       EfficacityState.NEUTRAL,      EfficacityState.RESISTED,    EfficacityState.NEUTRAL  }

        };

        public float GetMultiplierByCompareType(ElementType skillType, ElementType targetType)
        {
            switch (_typeComparator[(int)skillType, (int)targetType])
            {
                case EfficacityState.NODAMAGED:
                    return _noDamagedMultiplier;

                case EfficacityState.RESISTED:
                    return _resistMultiplier;

                case EfficacityState.NEUTRAL:
                    return _neutralMultiplier;

                case EfficacityState.EFFECTIVE:
                    return _effectiveMultiplier;

                case EfficacityState.ULTRAEFFECTIVE:
                    return _ultraEffectiveMultiplier;

                default:
                    return 1;
            }
        }

        public ElementType GetWeaknessType(ElementType target)
        {
            switch (target)
            {
                case ElementType.FIRE:
                    return ElementType.WATER;

                case ElementType.GRASS:
                    return ElementType.FIRE;

                case ElementType.GROUND:
                    return ElementType.GRASS;

                case ElementType.ELECTRIC:
                    return ElementType.GROUND;

                case ElementType.WATER:
                    return ElementType.ELECTRIC;

                default:
                    return ElementType.ELECTRIC;
            }
        }
    }
}
