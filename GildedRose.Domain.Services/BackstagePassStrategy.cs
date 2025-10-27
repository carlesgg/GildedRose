using GildedRose.Domain.Contracts;
using GildedRose.Domain.Entities;

namespace GildedRose.Domain.Services
{
    public class BackstagePassStrategy : IUpdateStrategy
    {
        public void Update(Item item)
        {
            switch(item.SellIn)
            {
                case > 10:
                    IncreaseQuality(item, 1);
                    break;
                case > 5:
                    IncreaseQuality(item, 2);
                    break;
                case >= 0:
                    IncreaseQuality(item, 3);
                    break;
            }

            item.SellIn--;

            if (item.SellIn < 0)
                item.Quality = 0;
        }

        private void IncreaseQuality(Item item, int amount)
        {
            if (item.Quality < 50)
            {
                item.Quality = Math.Min(item.Quality + amount, 50);
            }
        }
    }
}
