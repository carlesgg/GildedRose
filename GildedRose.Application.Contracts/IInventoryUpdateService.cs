using GildedRose.Domain.Entities;

namespace GildedRose.Application.Contracts
{
    public interface IInventoryUpdateService
    {
        public void UpdateAllItems(IList<Item> items);
    }
}
