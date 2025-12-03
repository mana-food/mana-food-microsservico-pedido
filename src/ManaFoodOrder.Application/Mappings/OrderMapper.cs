using AutoMapper;
using ManaFoodOrder.Application.Dtos;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.CreateOrder;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.DeleteOrder;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.UpdateOrder;

namespace ManaFoodOrder.Application.Mappings;

public sealed class OrderMapper : Profile
{
    public OrderMapper()
    {
        CreateMap<CreateOrderCommand, Order>()
            .ForMember(dest => dest.Products, opt => opt.Ignore()); 
        CreateMap<UpdateOrderCommand, Order>()
            .ForMember(dest => dest.Products, opt => opt.Ignore());
        CreateMap<DeleteOrderCommand, Order>();
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));
        CreateMap<OrderProduct, ProductOrderDto>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity));
    }
}
