using System.IO;
using System.Text;

namespace Crytek.FileFormats.Pak
{
    public static class PakUtil
    {
        public static string NormalizeFilename(string originalFilename)
        {
            if (originalFilename.EndsWith("."))
            {
                string result = originalFilename.ToLower().Replace("/", "\\").Trim();
                return result.Substring(0, result.Length - 1);
            }
            return originalFilename.ToLower().Replace("/", "\\");
        }

        public static string ReadFilename(BinaryReader br, int length)
        {
            return NormalizeFilename(Encoding.UTF8.GetString(br.ReadBytes(length)));
        }
    }
}
