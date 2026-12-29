using NUnit.VisualStudio.TestAdapter;
using System.Net;
using TransitRealtime;
using TranslinkAPIAutomation;
using TranslinkAPIAutomation.Client;
using TranslinkAPIAutomation.Helpers;


namespace UnitTests
{
    public class Tests
    {
        private string apikey;
        private ApiClient client;

        [SetUp]
        public void Setup()
        {
            apikey = System.Environment.GetEnvironmentVariable("API_KEY"); 
            client = new ApiClient(apikey);

        }

        [Test]
        public async Task ShouldReturnSuccessfulStatusCode()
        {
            using var response = await client.getFetchRequest();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Translink API did not return a successful HTTP response");
        }

        [Test]
        public async Task ShouldHaveHeaderInFeedMessage()
        {
            using var response = await client.getFetchRequest();
            var feed = await client.getFeed(response);
            Assert.That(feed.Header, Is.Not.Null);
        }

        [Test]
        public async Task ShouldHaveUniqueVehicleIDs()
        {
            var lookup = "99";
            using var response = await client.getFetchRequest();
            var feed = await client.getFeed(response);
            EntityParser parser = new EntityParser(feed.Entities);

            Dictionary<string, FeedEntity> entries = listUniqueVehicles(feed, lookup);

            Assert.That(entries.Count, Is.EqualTo(parser.getVehicles(lookup).Count));
        }



        Dictionary<string, FeedEntity> listUniqueVehicles(FeedMessage feed, string lookup)
        {

            string baseDir = AppContext.BaseDirectory;
            string rawRoutePath = Path.Combine(baseDir, "..", "..", "..", "data", "routes.csv");
            string cleanRoutePath = Path.GetFullPath(rawRoutePath);

            RouteNameHelper helper = new RouteNameHelper(rawRoutePath);
            Dictionary<string, FeedEntity> entries = new System.Collections.Generic.Dictionary<string, FeedEntity>();

            foreach (var entity in feed.Entities)
            {
                var Id = entity.Vehicle.Vehicle.Id;

                var filterRouteId = helper.getRouteID(lookup);
                var entityRouteId = entity.Vehicle.Trip.RouteId;
                if (filterRouteId == entityRouteId)
                {
                    if (entries.ContainsKey(Id))
                    {
                        var entityTimeStamp = DateTimeOffset.FromUnixTimeSeconds((long)entity.Vehicle.Timestamp).DateTime;
                        var keyTimeStamp = DateTimeOffset.FromUnixTimeSeconds((long)entries[Id].Vehicle.Timestamp).DateTime;
                        if (keyTimeStamp < entityTimeStamp)
                        {
                            entries[Id] = entity;
                        }
                    }
                    else
                    {
                        entries.Add(Id, entity);
                    }
                }
            }

            return entries;
        }

    }
}
