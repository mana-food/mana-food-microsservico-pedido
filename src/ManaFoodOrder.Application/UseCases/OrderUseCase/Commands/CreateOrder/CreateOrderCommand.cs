using MediatR;
using ManaFoodOrder.Application.Dtos;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.CreateOrder;

public sealed record CreateOrderCommand(
    int PaymentMethod,
    List<ProductOrderDto> Products) : IRequest<OrderDto>;
