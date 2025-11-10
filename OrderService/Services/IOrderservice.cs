using OrderService.Models;

namespace OrderService.Services
{
    public interface IOrderservice
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);

        Task<Order> CreateAsync(Order order);

        Task<bool> UpdateAsync(int id, Order order);

        Task<bool> DeleteAsync(int id);


    }

}
