using GildedRose.Application.Contracts;
using GildedRose.Domain.Entities;
using GildedRose.Domain.RepositoryContracts;
using GildedRoseRefactored.Domain.Services;

namespace GildedRose.Application.Services.Implementations
{
    public class InventoryUpdateService() : IInventoryUpdateService
    {
        public void UpdateAllItems(IList<Item> items)
        {

            foreach (var item in items)
            {
                var strategy = ItemUpdateStrategyFactory.GetStrategy(item.Name);
                strategy.Update(item);
            }
        }
    }
}