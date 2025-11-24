using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerFilesGenerator.Models.Common
{
    public class StatEntry
    {
        public bool Percent { get; private set; } = false;
        public float Value { get; private set; } = 0;

        public StatEntry(float value, bool percent)
        {
            Value = value;
            Percent = percent;
        }
        public float Apply(float value, bool direction)
        {
            float result = value;
            if (direction)
            {
                if (Percent)
                    result += (float)Math.Round((double)((result / 100) * Value));
                else
                    result += Value;
            }
            else
            {
                if (Percent)
                    result -= (float)Math.Round((double)((result / 100) * Value));
                else
                    result -= Value;
            }
            return result;
        }
    }
}
