namespace Ordering.Application.Orders.Queries.GetOrdersbyName;

public record GetOrdersByNameQuery(string Name) : IQuery<GetOrdersByNameResult>; 

public record GetOrdersByNameResult(IEnumerable<OrderDto> Orders);