using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ECommerce.DTO
{
    public class CheckoutDTO
    {
        public int UserID { get; set; }

        // Billing info
        public string FullName { get; set; }
        public string BillingAddress { get; set; }
        public string BillingCity { get; set; }
        public string BillingState { get; set; }
        public string BillingZip { get; set; }
        public string Phone { get; set; }

        // Shipping info
        public string ShippingAddress { get; set; }
        public string ShippingCity { get; set; }
        public string ShippingState { get; set; }
        public string ShippingZip { get; set; }
        public string ShippingMethod { get; set; }

        // Payment (optional)
        public string PaymentMethod { get; set; }

        // Cart
        public List<CartDTO> CartItems { get; set; } = new List<CartDTO>();
    }
}