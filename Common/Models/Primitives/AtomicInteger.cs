using System.Threading;

namespace Common.Models.Primitives
{
    public class AtomicInteger
    {
        private int m_value;

        public AtomicInteger()
            : this(0)
        { }

        public AtomicInteger(int initialValue)
        {
            Value = initialValue;
        }
        public int Value
        {
            get => m_value; set => m_value = value;
        }
        public int IncrementAndGet()
        {
            return Interlocked.Increment(ref m_value);
        }
        public int DecrementAndGet()
        {
            return Interlocked.Decrement(ref m_value);
        }
    }
}
