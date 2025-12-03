using System.Linq.Expressions;

namespace ManaFoodOrder.Application.Interfaces;

public interface IOrderRepository : IBaseRepository<Order>
{
    Task<IEnumerable<Order>> GetApprovedOrdersAsync(CancellationToken cancellationToken);
    Task<List<Order>> GetAllActive(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken);
    Task<Order?> GetByIdWithProductsAsync(Guid id);
    Task UpdateAsync(Order order);
}
