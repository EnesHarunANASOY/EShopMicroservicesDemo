using Microsoft.EntityFrameworkCore;
namespace Ordering.Application.Orders.Commands.UpdateOrder;

public class UpdateOrderHandle(IApplicationDbContext dbContext) : ICommandHandler<UpdateOrderCommand, UpdateOrderResult>
{
    public async Task<UpdateOrderResult> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        //Update Order entity from command object
        //save to database
        //return result

        var orderId = OrderId.Of(command.Order.Id);
        var order = await dbContext.Orders.FirstOrDefaultAsync(x=>x.Id == orderId,cancellationToken);

        if(order is null)
        {
            throw new OrderNotFoundException(command.Order.Id);   
        }

        updateOrderWithNewValues(order,command.Order);

        dbContext.Orders.Update(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateOrderResult(true);
    }

    private void updateOrderWithNewValues(Order order, OrderDto orderDto)
    {
        var updatedShippingAddress = Address.Of(orderDto.ShippingAddress.FirstName,orderDto.ShippingAddress.LastName,
        orderDto.ShippingAddress.EmailAddress,orderDto.ShippingAddress.AddressLine,orderDto.ShippingAddress.Country,orderDto.ShippingAddress.State,orderDto.ShippingAddress.ZipCode);
        var updatedBillingAddress = Address.Of(orderDto.BillingAddress.FirstName,orderDto.BillingAddress.LastName,
        orderDto.BillingAddress.EmailAddress,orderDto.BillingAddress.AddressLine,orderDto.BillingAddress.Country,orderDto.BillingAddress.State,orderDto.BillingAddress.ZipCode);
        var updatedPayment = Payment.Of(orderDto.Paymnet.CardName,orderDto.Paymnet.CardNumber,orderDto.Paymnet.Expiration,orderDto.Paymnet.Cvv,orderDto.Paymnet.PaymentMethod);

        order.Update(
            orderName: OrderName.Of(orderDto.OrderName),
            shippingAddress: updatedShippingAddress,
            billingAddress: updatedBillingAddress,
            payment: updatedPayment,
            status: orderDto.Status
        );
    }
}
