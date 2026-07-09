namespace E_Commerce.Domain.Entities;

// The basket's Id is a string (e.g. a buyer/session Guid) because it's
// the Redis key the whole document is stored and looked up under.
public class CustomerBasket
{
    public string Id { get; set; } = string.Empty;
    public List<BasketItem> Items { get; set; } = [];

    public CustomerBasket()
    {
    }

    public CustomerBasket(string id)
    {
        Id = id;
    }
}
