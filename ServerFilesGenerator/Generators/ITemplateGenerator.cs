using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerFilesGenerator.Generators
{
    public interface ITemplateGenerator
    {
        void GeneralTemplateFiles(string outPath);
    }
}
