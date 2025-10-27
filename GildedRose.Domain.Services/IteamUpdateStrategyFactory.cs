using GildedRose.Domain.Contracts;
using GildedRose.Domain.Services;

namespace GildedRoseRefactored.Domain.Services
{
    public static class ItemUpdateStrategyFactory
    {
        public static IUpdateStrategy GetStrategy(string itemName)
        {
            return itemName switch
            {
                "Aged Brie" => new AgedItemStrategy(),
                "Backstage passes to a TAFKAL80ETC concert" => new BackstagePassStrategy(),
                "Sulfuras, Hand of Ragnaros" => new SulfurasItemStrategy(),
                "Conjured Mana Cake" => new ConjuredItemStrategy(),
                _ => new StandardItemStrategy(),
            };
        }
    }
}
