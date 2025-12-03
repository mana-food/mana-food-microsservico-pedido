using MediatR;
using ManaFoodOrder.Application.Dtos;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
