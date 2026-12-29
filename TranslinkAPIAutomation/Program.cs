using ProtoBuf;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using TransitRealtime;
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
            
            HttpResponseMessage request;
            FeedMessage feed;
            
            try
            {
                request = await client.getFetchRequest();
                feed = await client.getFeed(request);
            }
            catch(HttpRequestException e)
            {
                Console.WriteLine(e.Message.ToString());
                throw;
            }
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
