using System;
using System.Threading.Tasks;

namespace asyncExample
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Starting my morning...");

                await TakeAShower();
                await DriveToWork();

                Console.WriteLine("Made it to work!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static async Task TakeAShower()
        {
            Console.WriteLine("Taking a shower...");
            await Task.Delay(2000);


            Console.WriteLine("Finished showering.");
        }

        static async Task DriveToWork()
        {
            Console.WriteLine("Driving to work...");
            await Task.Delay(3000);

            Console.WriteLine("Arrived at work.");
        }
    }
}