using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Extensions;

public class InitialData
{
    public static IEnumerable<Customer> Customers =>
    [
        Customer.Create(CustomerId.Of(new Guid("f3c9b2a7-8d41-4e3f-9b6c-2a1d7f5e8c11")),"Enes","enes@mieninc.com"),
        Customer.Create(CustomerId.Of(new Guid("a7e5d4c2-19f3-4b8a-92e1-6c3f0d7b4a9e")),"Mina","mina@mieninc.com")
    ];

    public static IEnumerable<Product> Products =>
    [
        Product.Create(ProductId.Of(new Guid("9b1d6f3a-2c4e-4a87-b5d9-3e7f1c2a8d60")),"Iphone X",500),
        Product.Create(ProductId.Of(new Guid("c4e8a1b7-5f2d-4d93-9a6c-7b0e3f1a2d85")),"Samsung 10",400),
        Product.Create(ProductId.Of(new Guid("1f7c9a4e-3b2d-4e68-8d5a-0c9f2e7b6a31")),"Huawei Plus",300),
        Product.Create(ProductId.Of(new Guid("d8a3c5f1-7e2b-4b9a-91c6-2f0d8e3a7b54")),"Xiaomi Mi",450),
    ];

      public static IEnumerable<Order> OrdersWithItems
    {
        get
        {
            var address1 = Address.Of("Enes","Anasoy","enes@mieninc.com","AhlatliBel Mah. Saltuk Bugra Cad. No:90","Turkey","Ankara","06830");
            var address2 = Address.Of("Mina","Anasoy","mina@mieninc.com","Pleasent Grove STE E 1000 S ","USA","Utah","27888");

            var payment1 = Payment.Of("Enes","5555555544444","12/28","355",1);
            var payment2 = Payment.Of("Mina","3445453455555","06/28","155",1);

            var order1 = Order.Create(OrderId.Of(Guid.NewGuid()),
                                      CustomerId.Of(new Guid("f3c9b2a7-8d41-4e3f-9b6c-2a1d7f5e8c11")),
                                      OrderName.Of("ORD_1"),
                                      shippingAddress: address1,
                                      billingAddress: address1,
                                      payment1);
            order1.Add(ProductId.Of(new Guid("9b1d6f3a-2c4e-4a87-b5d9-3e7f1c2a8d60")),2,500);
            order1.Add(ProductId.Of(new Guid("c4e8a1b7-5f2d-4d93-9a6c-7b0e3f1a2d85")),1,400);


            var order2 = Order.Create(OrderId.Of(Guid.NewGuid()),
                                      CustomerId.Of(new Guid("a7e5d4c2-19f3-4b8a-92e1-6c3f0d7b4a9e")),
                                      OrderName.Of("ORD_2"),
                                      shippingAddress: address2,
                                      billingAddress: address2,
                                      payment2);

            order2.Add(ProductId.Of(new Guid("d8a3c5f1-7e2b-4b9a-91c6-2f0d8e3a7b54")),2,450);
            order2.Add(ProductId.Of(new Guid("1f7c9a4e-3b2d-4e68-8d5a-0c9f2e7b6a31")),1,300);

            return [order1,order2];
        }
    }


    
}
