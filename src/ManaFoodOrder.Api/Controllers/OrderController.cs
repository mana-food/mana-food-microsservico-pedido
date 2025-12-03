using ManaFoodOrder.Application.Dtos;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.CreateOrder;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.DeleteOrder;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Commands.UpdateOrder;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetAllOrders;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetOrderById;
using ManaFoodOrder.Application.UseCases.OrderUseCase.Queries.GetApprovedOrders;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ManaFoodOrder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllOrdersQuery());
        return Ok(result);
    }

    [HttpGet("approved")]
    public async Task<IActionResult> GetApproved()
    {
        var result = await _mediator.Send(new GetApprovedOrdersQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrderCommand command)
    {
        if (id != command.Id) return BadRequest();
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteOrderCommand(id));
        return NoContent();
    }
}
