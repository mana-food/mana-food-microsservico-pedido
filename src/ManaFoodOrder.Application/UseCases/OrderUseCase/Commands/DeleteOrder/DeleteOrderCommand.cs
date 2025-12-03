using MediatR;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.DeleteOrder;

public sealed record DeleteOrderCommand(Guid Id) : IRequest<Unit>;
