using System;

namespace HECSFramework.Core
{
    public sealed partial class BaseValueModifiersFloatContainer : ModifiersContainer<float>
    {
        public override float GetCalculatedValue()
        {
            if (!isDirty)
                return calculatedValue;

            isDirty = false;
            calculatedValue = GetCalculatedValue(baseValue);
            return calculatedValue;
        }

        public override float GetCalculatedValue(float value)
        {
            var result = value;

            foreach (var bucket in modifiers.Values)
            {
                foreach (var valueMod in bucket)
                {
                    var processValue = value;
                    valueMod.Modifier.Modify(ref processValue);
                    result += processValue - value;
                }
            }

            return result;
        }
    }
}
