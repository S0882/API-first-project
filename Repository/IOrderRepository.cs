using Entities;

namespace Repository
{
    public interface IOrderRepository
    {
        Task<Order?> AddAsync(Order order);
        Task<Order?> GetByIdAsync(int id);
    }
}