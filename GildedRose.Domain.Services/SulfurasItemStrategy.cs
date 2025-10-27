using GildedRose.Domain.Contracts;
using GildedRose.Domain.Entities;

namespace GildedRose.Domain.Services
{
    public class SulfurasItemStrategy : IUpdateStrategy
    {
        public void Update(Item item)
        {
            // "Sulfuras" is a legendary item and does not change in Quality or SellIn
        }
    }
}
