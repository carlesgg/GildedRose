using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRose.Implementations
{
    public static class ConsoleInputService
    {
        public static int AskNumberOfDays()
        {
            int days;
            do
            {
                Console.WriteLine("Enter the number of days to simulate (positive integer): ");
            } while (!int.TryParse(Console.ReadLine(), out days) || days < 1);
            
            return days;
        }
    }
}
