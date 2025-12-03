using AutoMapper;
using MediatR;
using ManaFoodOrder.Application.Dtos;
using ManaFoodOrder.Application.Interfaces;
using ManaFoodOrder.Domain.Enums;

namespace ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetApprovedOrders;

public class GetApprovedOrdersHandler : IRequestHandler<GetApprovedOrdersQuery, IEnumerable<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetApprovedOrdersHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderDto>> Handle(GetApprovedOrdersQuery request, CancellationToken cancellationToken)
    {
        var approvedOrders = await _orderRepository.GetApprovedOrdersAsync(cancellationToken);
        return _mapper.Map<IEnumerable<OrderDto>>(approvedOrders);
    }
}
