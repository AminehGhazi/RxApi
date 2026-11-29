using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Infrustructure.Configurations
{
    public class IniReader: IIniReader
    {
        private readonly  string _filePath;

        public IniReader(string filePath)
        {
            _filePath = filePath;
        }

        public string GetValue(string pSection, string pKey)
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException($"File not found: {_filePath}");

            string currentSection = string.Empty;

            foreach (var line in File.ReadAllLines(_filePath))
            {
                var trimmed = line.Trim();

                // بخش [Section]
                if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                {
                    currentSection = trimmed.Substring(1, trimmed.Length - 2);
                    continue;
                }

                // خط خالی یا کامنت
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith(";"))
                    continue;

                // key=value
                if (currentSection.Equals(pSection, StringComparison.OrdinalIgnoreCase) &&
                    trimmed.StartsWith(pKey + "=", StringComparison.OrdinalIgnoreCase))
                {
                    var parts = trimmed.Split('=', 2);
                    if (parts.Length == 2)
                        return parts[1].Trim().Trim('"');
                }
            }

            return null; // اگر پیدا نشد
        }
    }
}
