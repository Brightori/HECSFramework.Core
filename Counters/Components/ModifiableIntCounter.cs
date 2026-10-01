using System;
using System.Collections.Generic;
using HECSFramework.Core;

namespace Components
{
    public partial class ModifiableIntCounter : ICounterModifiable<int>, IDisposable
    {
        private int currentValue;
        public int Value => currentValue;
        public int MaxValue => modifiersContainer.GetCalculatedValue();
        public int Id { get; private set; }
        public int GetForceCalculatedValue => modifiersContainer.GetForceCalculatedValue();

        public int SetupValue => currentValue;

        protected ModifiersIntContainer modifiersContainer = new ModifiersIntContainer();

        public void Setup(int key, int baseValue)
        {
            Id = key;
            modifiersContainer.SetBaseValue(baseValue);
            currentValue = modifiersContainer.GetCalculatedValue();
        }

        public void AddModifier(Guid owner, IModifier<int> modifier)
        {
            var oldValue = currentValue;
            var oldCalculated = modifiersContainer.GetCalculatedValue();

            modifiersContainer.AddModifier(owner, modifier);
            modifiersContainer.GetCalculatedValue();

            UpdateValueWithModifiers(oldValue, oldCalculated);
        }

        public void RemoveModifier(Guid owner, IModifier<int> modifier, bool unique = false)
        {
            var oldValue = currentValue;
            var oldCalculated = modifiersContainer.GetCalculatedValue();

            modifiersContainer.RemoveModifier(owner, modifier, unique);

            UpdateValueWithModifiers(oldValue, oldCalculated);
        }

        public void RemoveModifier(Guid modifierGUID, bool unique = false)
        {
            var oldValue = currentValue;
            var oldCalculated = modifiersContainer.GetCalculatedValue();

            modifiersContainer.RemoveModifier(modifierGUID, unique);

            UpdateValueWithModifiers(oldValue, oldCalculated);
        }

        public void RemoveModifier(int modifierID, bool unique = false)
        {
            var oldValue = currentValue;
            var oldCalculated = modifiersContainer.GetCalculatedValue();

            modifiersContainer.RemoveModifier(modifierID, unique);

            UpdateValueWithModifiers(oldValue, oldCalculated);
        }

        public void AddUniqueModifier(Guid owner, IModifier<int> modifier)
        {
            var oldValue = currentValue;
            var oldCalculated = modifiersContainer.GetCalculatedValue();

            modifiersContainer.AddUniqueModifier(owner, modifier);

            UpdateValueWithModifiers(oldValue, oldCalculated);
        }

        public void SetValue(int value)
        {
            var calc = modifiersContainer.GetCalculatedValue();
            currentValue = value > calc ? calc : value;
        }

        public void ChangeValue(int value)
        {
            var upd = currentValue + value;
            var calc = modifiersContainer.GetCalculatedValue();

            if (upd > calc)
                currentValue = calc;
            else
                currentValue = upd;
        }

        private void UpdateValueWithModifiers(int oldValue, int oldCalculated)
        {
            var calc = modifiersContainer.GetCalculatedValue();

            if (oldCalculated <= 0)
            {
                currentValue = calc;
                return;
            }

            var scaled = (long)oldValue * calc;
            var result = scaled / oldCalculated;

            if (scaled % oldCalculated > 0)
                result++;

            currentValue = (int)result;
        }

        public void Dispose()
        {
            modifiersContainer.Clear();
        }

        public void Reset()
        {
            modifiersContainer.Reset();
            currentValue = modifiersContainer.GetCalculatedValue();
        }

        public IEnumerable<IModifier<int>> GetModifiers() => modifiersContainer.GetModifiers();

        public void SetIsDirty()
        {
            var oldValue = currentValue;
            var oldCalculated = modifiersContainer.GetCalculatedValue();
            modifiersContainer.SetDirty();
            UpdateValueWithModifiers(oldValue, oldCalculated);
        }
    }
}