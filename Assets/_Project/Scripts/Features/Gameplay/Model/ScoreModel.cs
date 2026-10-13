using System;

namespace Recreo.Gameplay
{
    public class ScoreModel
    {
        public event Action<int> Changed;

        public int Value { get; private set; }

        public void Add(int points)
        {
            Value += points;
            Changed?.Invoke(Value);
        }

        public void Reset()
        {
            Value = 0;
            Changed?.Invoke(Value);
        }
    }
}
