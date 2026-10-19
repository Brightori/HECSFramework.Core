using System;

namespace HECSFramework.Core
{
    public static class ModifiersCalculation
    {
        public static float GetResult(float modifiedValue, in float parametr, ModifierCalculationType modifierCalculationType, ModifierValueType modifierValueType)
        {
            switch (modifierValueType)
            {
                case ModifierValueType.Value:
                    switch (modifierCalculationType)
                    {
                        case ModifierCalculationType.Add:
                            return modifiedValue + parametr;
                        case ModifierCalculationType.Subtract:
                            return modifiedValue - parametr;
                        case ModifierCalculationType.Multiply:
                            return modifiedValue * parametr;
                        case ModifierCalculationType.Divide:
                            if (parametr > 0)
                                return modifiedValue / parametr;
                            break;
                    }
                    break;
                case ModifierValueType.Percent:
                    switch (modifierCalculationType)
                    {
                        case ModifierCalculationType.Add:
                            return modifiedValue + modifiedValue * parametr / 100;
                        case ModifierCalculationType.Subtract:
                            return modifiedValue - modifiedValue * parametr / 100;
                        case ModifierCalculationType.Multiply:
                            return modifiedValue * parametr / 100;
                        case ModifierCalculationType.Divide:
                            if (parametr > 0)
                                return modifiedValue * 100 / parametr;
                            break;
                    }
                    break;
            }

            return modifiedValue;
        }

        public static int GetResult(in int modifiedValue, in int parametr, ModifierCalculationType modifierCalculationType, ModifierValueType modifierValueType)
        {
            switch (modifierValueType)
            {
                case ModifierValueType.Value:
                    switch (modifierCalculationType)
                    {
                        case ModifierCalculationType.Add:
                            return modifiedValue + parametr;
                        case ModifierCalculationType.Subtract:
                            return modifiedValue - parametr;
                        case ModifierCalculationType.Multiply:
                            return modifiedValue * parametr;
                        case ModifierCalculationType.Divide:
                            if (parametr > 0)
                                return modifiedValue / parametr;
                            break;
                    }
                    break;
                case ModifierValueType.Percent:
                    switch (modifierCalculationType)
                    {
                        case ModifierCalculationType.Add:
                            return modifiedValue + PercentOf(modifiedValue, parametr);
                        case ModifierCalculationType.Subtract:
                            return modifiedValue - PercentOf(modifiedValue, parametr);
                        case ModifierCalculationType.Multiply:
                            return PercentOf(modifiedValue, parametr);
                        case ModifierCalculationType.Divide:
                            if (parametr > 0)
                                return (int)MathF.Round(modifiedValue * 100f / parametr);
                            break;
                    }
                    break;
            }

            return modifiedValue;
        }

        private static int PercentOf(int value, int percent) => (int)MathF.Round(value * percent / 100f);
    }
}
