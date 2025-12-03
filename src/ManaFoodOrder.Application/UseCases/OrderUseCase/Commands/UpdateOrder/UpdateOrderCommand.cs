using MediatR;
using ManaFoodOrder.Application.Dtos;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.UpdateOrder;

public sealed record UpdateOrderCommand(
    Guid Id,
    int OrderStatus) : IRequest<OrderDto>;
