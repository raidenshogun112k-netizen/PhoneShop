using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneShop.Models
{
    public class OrderDetails
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int? ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Orders? Orders { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

    }
}
