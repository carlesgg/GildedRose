using GildedRose.Domain.Entities;

namespace GildedRose.Domain.RepositoryContracts
{
    public interface IItemRepository
    {
        IList<Item> GetInitialItems();
    }
}
