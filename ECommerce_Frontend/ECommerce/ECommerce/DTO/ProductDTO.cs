using System;

namespace ECommerce.DTO
{
    public class ProductDTO
    {
        public int ProductID { get; set; }       // Primary Key
        public int RetailerID { get; set; }      // Foreign Key -> Retailers
        public int CategoryID { get; set; }      // Foreign Key -> Categories

        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int QuantityAvailable { get; set; }

        public int RemainingQuantity { get; set; }  // ✅ Needed for "Out of Stock" logic

        // Product Image (via URL from API)
        public string ImageURL { get; set; }
    }
}
