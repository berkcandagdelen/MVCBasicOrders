using System.Collections.Generic;

namespace MvcEmptyProject.Models
{
    public class CustomerOrderViewModel
    {
        public Customer Customer { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }
}
