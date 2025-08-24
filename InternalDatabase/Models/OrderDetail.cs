using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternalDatabase.Models
{
    public class OrderDetail : Base
    {
        public int ProductId { get; set; }
        public int OrderId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
        public string ProductName { get; set; }
        public decimal Qty { get; set; }
        public decimal Price { get; set; }
        public List<TaxableItem> TaxableItems  { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DiscountAfterTax { get; set; }
        public decimal Total { get; set; }
        public decimal Net { get; set; }
        [ForeignKey(nameof(OrderId))]

        public virtual Order Order { get; set; }

    }

    public class TaxableItem : Base
    {
        private decimal amount1 = 0;
        private decimal rate1 = 0;

        public string taxType { get; set; } 
        public decimal amount { get => amount1; set { amount1 = value; } }
        public string subType { get; set; } 
        public decimal rate { get => rate1; set { rate1 = value; } }
        public virtual OrderDetail  OrderDetail { get; set; }
    }
}
