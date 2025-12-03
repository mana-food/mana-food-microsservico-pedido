using MediatR;
using ManaFoodOrder.Application.Dtos;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetAllOrders;

public sealed record GetAllOrdersQuery : IRequest<List<OrderDto>>;
