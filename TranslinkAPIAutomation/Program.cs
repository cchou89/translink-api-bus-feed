using ProtoBuf;
using System.Linq;
using System.Net;
using TransitRealtime;

using System.IO;
using System.Text;
using TranslinkAPIAutomation.Client;
using TranslinkAPIAutomation.Parser;

namespace TranslinkAPIAutomation
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var targetVehicle = args[0];
            var apiKey = Environment.GetEnvironmentVariable("API_KEY");
         
            ApiClient client = new ApiClient(apiKey);
            var request = await client.getFetchRequest();
            var feed = await client.getFeed(request);
            
            var parser = new FeedParser(feed); 

            var vehicles = parser.getVehicles(targetVehicle);

            Console.WriteLine();

            foreach (var entity in vehicles)
            {
                entity.printEntry();
            }
            Console.WriteLine();
            Console.WriteLine($"{"Total:",-18}{vehicles.Count,28}");
        }

    }
}
