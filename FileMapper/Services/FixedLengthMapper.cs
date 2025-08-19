using FileMapper.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileMapper.Services
{
    public static class FixedLengthMapper
    {
        // Convert from fixed-length text line -> Dictionary<string, string>
        public static Dictionary<string, string> MapFromFixedLengthLine(string line, List<FieldConfig> config)
        {
            var result = new Dictionary<string, string>();

            foreach (var field in config)
            {
                // Extract substring for this field
                string rawValue = line.Substring(field.StartPosition, field.Length);

                // Trim if blank padding
                if (field.WithBlankLeft || field.WithBlankRight)
                    rawValue = rawValue.Trim();

                // Remove leading zeros if needed
                if (!field.WithZeroLeft && field.Form == "N")
                    rawValue = rawValue.TrimStart('0');

                result[field.PropertyName] = rawValue;
            }

            return result;
        }

        // Convert from Dictionary<string, string> -> fixed-length text line
        public static string MapToFixedLengthLine(Dictionary<string, string> values, List<FieldConfig> config)
        {
            char[] lineArray = new char[config.Max(f => f.StartPosition + f.Length)];

            // Fill with spaces initially
            for (int i = 0; i < lineArray.Length; i++)
                lineArray[i] = ' ';

            foreach (var field in config)
            {
                string value = values.ContainsKey(field.PropertyName) ? values[field.PropertyName] : "";

                // Apply padding rules
                if (field.WithZeroLeft && field.Form == "N")
                    value = value.PadLeft(field.Length, '0');
                else if (field.WithBlankLeft)
                    value = value.PadLeft(field.Length, ' ');
                else if (field.WithBlankRight)
                    value = value.PadRight(field.Length, ' ');

                // Insert into char array
                for (int i = 0; i < field.Length && i < value.Length; i++)
                    lineArray[field.StartPosition + i] = value[i];
            }

            return new string(lineArray);
        }
    }
}
