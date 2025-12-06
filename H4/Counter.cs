namespace H4
{
    public class Counter
    {
        private int min;
        private int max;
        private int value;
        public Counter(int minValue, int maxValue)
        {
            min = minValue;
            max = maxValue;
            value = min;
        }
        public void Increase()
        {
            value++;
            if (value > max)
            {
                value = min;
            }
        }
        public int GetValue()
        {
            return value;
        }
    }
}
