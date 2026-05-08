
using Marten.Schema;

namespace Catalog.API.Data;

public class CatalogInitialData : IInitialData
{
    public async Task Populate(IDocumentStore store, CancellationToken cancellation)
    {
        using var session = store.LightweightSession();

        if (await session.Query<Product>().AnyAsync())
        {
            return;
        }

        //MARTEN UPSERT will cater for existing records
        session.Store<Product>(GetPreconfiguredProducts());
        await session.SaveChangesAsync();


    }

    private IEnumerable<Product> GetPreconfiguredProducts() => new List<Product>()
    {
        new Product()
        {
            Id= new Guid("0b1f5b92-99d9-40e7-b589-dc14487b14db"),
            Name = "IPhone X",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-1.png",
            Price = 950.00M,
            Category = new List<string>{"Smart Phone"}
        },
        new Product()
        {
            Id= new Guid("8d5eab74-6b35-4b4a-8f29-5b7e808caa37"),
            Name = "Samsung 10",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-2.png",
            Price = 840.00M,
            Category = new List<string>{"Smart Phone"}
        },
        new Product()
        {
            Id= new Guid("2a9e1bb9-8448-4b5f-9337-41c8b1e2c8c2"),
            Name = "Huawei Plus",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-3.png",
            Price = 540.00M,
            Category = new List<string>{"White Appliances"}
        },
        new Product()
        {
            Id= new Guid("4c8cf6b2-d74f-46c4-a057-36ed74a59a53"),
            Name = "Xiamo Mi 9",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-4.png",
            Price = 470.00M,
            Category = new List<string>{"White Appliances"}
        },
        new Product()
        {
            Id= new Guid("5e2d79d4-3e50-4a3a-a0b0-22cb3640b2b8"),
            Name = "HTC U11+ Plus",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-5.png",
            Price = 380.00M,
            Category = new List<string>{"Smart Phones" }
        },
        new Product()
        {
            Id= new Guid("22bb8c72-2707-40e2-88b3-fca3eb6b2295"),
            Name = "LP G7 ThinQ",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-6.png",
            Price = 240.00M,
            Category = new List<string>{"Home Kitchen" }
        },
        new Product()
        {
            Id= new Guid("f5278f39-16b7-41aa-9c4a-c2e62f7b9a90"),
            Name = "Panasonic Lumix",
            Description= "This phone is the comany's biggest chanhe to its first phone.",
            ImageFile ="product-7.png",
            Price = 240.00M,
            Category = new List<string>{"Camera" }
        }

    };
}
