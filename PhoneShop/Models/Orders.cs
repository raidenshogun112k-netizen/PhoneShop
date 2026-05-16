using System.ComponentModel.DataAnnotations;

namespace PhoneShop.Models
{
    public class Orders
    {
        [Key]
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set;  }
        public DateTime? OrderDate { get; set; }
        public IList<OrderDetails>? Details { get; set; }
    }
}
