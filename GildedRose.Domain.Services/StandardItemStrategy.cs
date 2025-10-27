using GildedRose.Domain.Contracts;
using GildedRose.Domain.Entities;

namespace GildedRose.Domain.Services
{
    public class StandardItemStrategy : IUpdateStrategy
    {
        public void Update(Item item)
        {
            DecreaseQuality(item);
            item.SellIn--;

            if (item.SellIn < 0)
            {
                DecreaseQuality(item);
            }
        }

        protected void DecreaseQuality(Item item)
        {
            if (item.Quality > 0)
            {
                item.Quality--;
            }
        }
    }

}
