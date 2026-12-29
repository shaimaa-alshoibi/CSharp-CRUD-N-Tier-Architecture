using System;
using System.Collections.Generic;
using System.Text;
namespace CRUD_WithArch_NTier.Entities
{
    public class OrderItem
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

    }
}
