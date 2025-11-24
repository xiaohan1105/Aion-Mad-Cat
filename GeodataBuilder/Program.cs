using GeodataBuilder.Processes;

namespace GeodataBuilder
{
    class Program
    {
        static void Main(string[] args)
        {
            AionLevelsProcess process = new AionLevelsProcess();
            process.Process();
        }
    }
}
