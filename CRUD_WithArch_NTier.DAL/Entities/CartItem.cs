using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_WithArch_NTier.Entities
{
    public class CartItem
    {
        public int Quantity { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
