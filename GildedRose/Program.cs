using GildedRose.Application.Contracts;
using GildedRose.Application.Services;
using GildedRose.Domain.Entities;
using GildedRose.Domain.RepositoryContracts;
using GildedRose.Implementations;
using GildedRose.Infrastructure.Repositories;

namespace GildedRose;

public class Program
{
    static void Main()
    {
        /*var repository = new ItemRepository();
        var updater = new InventoryUpdateService();

        int days = ConsoleInputService.AskNumberOfDays();

        var items = repository.GetInitialItems();

        for (int day = 0; day < days; day++)
        {
            
            ConsoleOutputService.PrintItems($"Day {day}", items);
            updater.UpdateAllItems(items);
        }

        Console.WriteLine("Simulation complete.");*/
    }
}