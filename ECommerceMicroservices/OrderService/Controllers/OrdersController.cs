using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> DummyOrders = new()
        {
            new Order { Id = 1001, OrderDate = DateTime.Now.AddDays(-2), TotalAmount = 1149.98m, ItemsCount = 2 },
            new Order { Id = 1002, OrderDate = DateTime.Now.AddDays(-1), TotalAmount = 699.99m, ItemsCount = 1 },
            new Order { Id = 1003, OrderDate = DateTime.Now, TotalAmount = 149.99m, ItemsCount = 1 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetOrders()
        {
            return Ok(DummyOrders);
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int ItemsCount { get; set; }
    }
}
