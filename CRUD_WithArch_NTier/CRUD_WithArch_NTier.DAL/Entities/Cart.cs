using System;
using System.Collections.Generic;
using System.Text;
namespace CRUD_WithArch_NTier.Entities
{
    public class Cart
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
