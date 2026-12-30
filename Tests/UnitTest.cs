using Microsoft.VisualBasic;
using NUnit.VisualStudio.TestAdapter;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.CompilerServices;
using System.Timers;
using TransitRealtime;
using TranslinkAPIAutomation.Client;
using TranslinkAPIAutomation.Helpers;
using TranslinkAPIAutomation.Parser;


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
            Console.WriteLine("App should return a successful status code:");
            using var response = await client.getFetchRequest();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Translink API did not return a successful HTTP response");
        }

        [Test]
        public async Task ShouldHandleMissingAPIKey()
        {
            try
            {
                client = new ApiClient(null);
                using var response = await client.getFetchRequest();
            }
            catch (HttpRequestException e)
            {
                {
                    Assert.That(e.Message.Contains("API_KEY is missing. Please set as environment variable."));
                }
            }
        }

        [Test]
        public async Task ShouldHaveHeaderInFeedMessage()
        {
            using var response = await client.getFetchRequest();
            var feed = await client.getFeed(response);
            Assert.That(feed.Header, Is.Not.Null);
        }

        [Test]
        public async Task ShouldHaveSameNumberOfUniqueVehicleIDs()
        {
            var lookup = "99";
            using var response = await client.getFetchRequest();
            var feed = await client.getFeed(response);
            FeedParser parser = new FeedParser(feed);
            var uniqueVehicles = parser.getVehicles(lookup);

            Dictionary<string, FeedEntity> entries = listUniqueVehicles(feed, lookup);

            Assert.That(entries.Count, Is.EqualTo(uniqueVehicles.Count));
        }

        [Test]
        public async Task ShouldHaveMostRecentTimestamps()
        {
            var lookup = "99";
            using var response = await client.getFetchRequest();
            var feed = await client.getFeed(response);
            FeedParser parser = new FeedParser(feed);
            var uniqueVehicles = parser.getVehicles(lookup);

            Dictionary<string, FeedEntity> entries = listUniqueVehicles(feed, lookup);
            bool matched = true;
            foreach(var bus in uniqueVehicles)
            {
                var time = DateTimeOffset.FromUnixTimeSeconds((long)entries[bus.VehicleID].Vehicle.Timestamp).DateTime;
                if(bus.LastReported != time)
                    matched = false;
            }

            Assert.That(matched, Is.True);
        }

        [Test]
        public async Task ShouldThrowHttpRequestException()
        {
            try
            {
                client = new ApiClient("");
                using var response = await client.getFetchRequest();
            }
            catch (HttpRequestException e)
            {
                {
                    Assert.That(e.Message.Contains("API returned Status Code:"));
                }
            }
        }

        [Test]
        public async Task ShouldHandleInvalidFeedMessage()
        {
            var emptyFeed = new FeedMessage();
            try
            {
                var parser = new FeedParser(emptyFeed);
            }
            catch (InvalidDataException e)
            {
                {
                    Assert.That(e.Message.Contains("Transit data is invalid: Missing Header"));
                }
            }
        }

        [Test]
        public async Task ShouldHandleInvalidRouteName()
        {
            var lookup = "INVALID";
            using var response = await client.getFetchRequest();
            var feed = await client.getFeed(response);
            FeedParser parser = new FeedParser(feed);
            var uniqueVehicles = parser.getVehicles(lookup);
            Assert.That(uniqueVehicles.Count, Is.EqualTo(0));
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
