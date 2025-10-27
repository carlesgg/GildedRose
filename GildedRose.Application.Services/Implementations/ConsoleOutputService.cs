using GildedRose.Domain.Entities;

namespace GildedRose.Implementations
{
    public static class ConsoleOutputService
    {
        public static void PrintItems(string title, IList<Item> items)
        {
            Console.WriteLine($"\n-------------------------- {title} ---------------------------");
            Console.WriteLine("{0,-40} {1,8} {2,8}", "Name", "SellIn", "Quality");
            Console.WriteLine(new string('-', 60));

            foreach (var item in items)
            {
                Console.WriteLine("{0,-40} {1,8} {2,8}", item.Name, item.SellIn, item.Quality);
            }

            Console.WriteLine();
        }
    }
}
