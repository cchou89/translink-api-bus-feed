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
            return request;
        }

        public async Task<FeedMessage> getFeed(HttpResponseMessage request)
        {
            
            var stream = await request.Content.ReadAsStreamAsync();
            var feed = Serializer.Deserialize<FeedMessage>(stream);
            return feed;
        }

        public async Task<List<FeedEntity>> getEntities()
        {
            var request = await getFetchRequest();
            var feed = await getFeed(request);
            return feed.Entities;
        }
    }
}
