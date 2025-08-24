using System.Collections.Generic;

namespace InternalDatabase.Models
{
    public class Setting : Base
    {
        public string ProductId { get; set; }
        public string LicenseKey { get; set; }
        public string DatabaseVersion { get; set; }
        public string CustomerConfiguration { get; set; }  
       
    }


}
