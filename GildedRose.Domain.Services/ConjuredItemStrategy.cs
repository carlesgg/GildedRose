using GildedRose.Domain.Entities;
using GildedRose.Domain.Contracts;

namespace GildedRose.Domain.Services
{
    public class ConjuredItemStrategy : IUpdateStrategy
    {
        public void Update(Item item)
        {
            if (item.Quality > 0)
            {
                item.Quality -= 2; 
                if (item.Quality < 0)
                    item.Quality = 0;
            }

            item.SellIn--;

            if (item.SellIn < 0)
            {
                if (item.Quality > 0)
                {
                    item.Quality -= 2;
                    if (item.Quality < 0)
                        item.Quality = 0;
                }
            }
        }
    }
}
