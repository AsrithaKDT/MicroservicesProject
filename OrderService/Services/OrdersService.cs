using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Services
{
    public class OrdersService : IOrderservice
    {
        private readonly OrderDbContext _context;

        public OrdersService(OrderDbContext dbcontext)
        {
            _context = dbcontext;
        }


        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                                 .Include(o => o.OrderItems)
                                 .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                                 .Include(o => o.OrderItems)
                                 .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task<Order> CreateAsync(Order order)
        {
            order.TotalAmount = order.OrderItems.Sum(i => i.Price * i.Quantity);
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<bool> UpdateAsync(int id, Order order)
        {
            if (id != order.OrderId)
                return false;

            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
    