using ProtoBuf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Text;
using TransitRealtime;

namespace TranslinkAPIAutomation.Client
{
    public class ApiClient
    {
        private static string baseURL = "https://gtfsapi.translink.ca/v3/gtfsposition?apikey=";
        private HttpClient client;
        private string apiKey;

        public ApiClient(string apiKey)
        {
            client = new HttpClient();
            this.apiKey = apiKey;
        }

        public async Task<HttpResponseMessage> getFetchRequest()
        {
            if (apiKey == null)
            {
                throw new HttpRequestException("API_KEY is missing. Please set as environment variable.");
            }

            var request = await client.GetAsync(baseURL + $"{apiKey}");

            if (request.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new HttpRequestException($"API returned Status Code {request.StatusCode}");
            }
            return request;
        }

        public async Task<FeedMessage> getFeed(HttpResponseMessage request)
        {
            var stream = await request.Content.ReadAsStreamAsync();
            var feed = Serializer.Deserialize<FeedMessage>(stream);
            
            if (feed.Header == null)
                throw new HttpRequestException("Transit data is invalid: Missing Header");
            else if (feed.Entities.Count == 0)
                throw new HttpRequestException("There is no real-time information available");

            return feed;
        }

        public async Task<List<FeedEntity>> getEntities()
        {
            HttpResponseMessage request;
            FeedMessage feed;

            try
            {
                request = await getFetchRequest();
                feed = await getFeed(request);
            }
            catch (HttpRequestException e) 
            {
                Console.WriteLine(e.Message.ToString());
                feed = new FeedMessage();
            }

            return feed.Entities;
        }
    }
}
