using System;

namespace _Members.LYW._01.Scripts.Utility
{
    public class ComparableNotifyBeforeAfterValue<T>
        where T : struct, IComparable<T>
    {
        public delegate void OnValueChange(T before, T value);

        public event OnValueChange OnValueChanged;
        public event OnValueChange OnValueIncrease;
        public event OnValueChange OnValueDecrease;
        public event OnValueChange OnValueDeZero;

        private T _value;

        public T Value
        {
            get => _value;
            set
            {
                T before = _value;

                if (before.Equals(value))
                    return;

                int compare = value.CompareTo(before);
                bool isZero = value.Equals(default(T));

                _value = value;

                OnValueChanged?.Invoke(before, value);

                if (compare > 0)
                    OnValueIncrease?.Invoke(before, value);
                else if (compare < 0)
                    OnValueDecrease?.Invoke(before, value);

                if (isZero || value.CompareTo(default) < 0)
                    OnValueDeZero?.Invoke(before, value);
            }
        }

        public ComparableNotifyBeforeAfterValue() { }

        public ComparableNotifyBeforeAfterValue(T value)
        {
            _value = value;
        }
    }
}