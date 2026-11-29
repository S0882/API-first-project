using Repository.DB;

namespace Services
{
    public interface IOrderService
    {
        Task<Order?> GetByIdAsync(int id);
        Task<Order?> AddAsync(Order order);
    }
}