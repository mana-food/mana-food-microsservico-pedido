using MediatR;
using ManaFoodOrder.Application.Dtos;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetApprovedOrders;

public class GetApprovedOrdersQuery : IRequest<IEnumerable<OrderDto>>
{
}
