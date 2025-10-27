using GildedRose.Domain.Entities;
using GildedRose.Domain.RepositoryContracts;

namespace GildedRose.Infrastructure.Repositories.Implementations
{
    public class ItemRepository : IItemRepository
    {
        public IList<Item> GetInitialItems()
        {
            return new List<Item>
            {
                new() { Name = "Aged Brie", SellIn = 2, Quality = 0 },
                new() { Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7 },
                new() { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 },
                new() { Name = "Backstage passes to a TAFKAL80ETC concert", SellIn = 15, Quality = 20 },
                new() { Name = "Conjured Mana Cake", SellIn = 3, Quality = 6 }
            };
        }
    }
}
