using System.Collections.Generic;

namespace InternalDatabase.Models
{
    public class Product : Base
    {

        public string InternalId { get; set; }

        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Barcode { get; set; }
        public string DescaraptionEnglish { get; set; }

        public string ItemCode { get; set; }

        public string UnitCode { get; set; }


        public virtual ICollection<OrderDetail> OrderDetails  { get; set; }
    }

   
}
