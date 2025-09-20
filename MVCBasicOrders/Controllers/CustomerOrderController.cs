using Microsoft.AspNetCore.Mvc;
using MvcEmptyProject.Models;
using System.Collections.Generic;

namespace MvcEmptyProject.Controllers
{
    public class CustomerOrdersController : Controller
    {
        public IActionResult Index()
        {
            // Örnek müşteri
            var customer = new Customer
            {
                Id = 1,
                FirstName = "Berk",
                LastName = "Dağdelen",
                Email = "berk@example.com"
            };

            // Örnek siparişler
            var orders = new List<Order>
            {
                new Order { Id = 1, ProductName = "Laptop", Price = 25000m, Quantity = 1 },
                new Order { Id = 2, ProductName = "Mouse",  Price = 750m,   Quantity = 2 }
            };

            var vm = new CustomerOrderViewModel
            {
                Customer = customer,
                Orders = orders
            };

            return View(vm); // Index.cshtml'e gönder
        }
    }
}
