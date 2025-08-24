using System.Collections.Generic;

namespace Global.CodeTypesModel
{
    public class ModelType
    {
        public string Code { get; set; }
        public string Desc_en { get; set; }
        public string Desc_ar { get; set; }
        public override string ToString()
        {
            return $"{Code}-{Desc_en}-{Desc_ar}";
        }
    }
    
}
