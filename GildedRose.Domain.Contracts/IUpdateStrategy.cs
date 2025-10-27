using GildedRose.Domain.Entities;

namespace GildedRose.Domain.Contracts
{
    public interface IUpdateStrategy
    {
        void Update(Item item);
    }
}
