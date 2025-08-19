using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileMapper.Models
{
    public class FieldConfig
    {
        public string PropertyName { get; set; }
        public int StartPosition { get; set; }
        public int Length { get; set; }
        public string Form { get; set; }
        public bool Must { get; set; }
        public bool WithBlankLeft { get; set; }
        public bool WithBlankRight { get; set; }
        public bool WithZeroLeft { get; set; }
        public bool WithZeroRight { get; set; }
    }
}
