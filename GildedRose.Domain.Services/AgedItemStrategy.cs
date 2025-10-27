using GildedRose.Domain.Contracts;
using GildedRose.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRose.Domain.Services
{
    public class AgedItemStrategy : IUpdateStrategy
    {
        public void Update(Item item)
        {
            IncreaseQuality(item);
            item.SellIn--;

            if(item.SellIn > 0)
            {
                IncreaseQuality(item);
            }
        }

        private void IncreaseQuality(Item item)
        {
            if(item.Quality < 50)
            {
                item.Quality++;
            }
        }
    }
}
