using System;
using System.Collections.Generic;
using System.Text;
using TransitRealtime;
using TranslinkAPIAutomation.Helpers;
using TranslinkAPIAutomation.Model;

namespace TranslinkAPIAutomation.Parser
{
    public class FeedParser
    {
        private DirectionHelper directionHelper;
        private RouteNameHelper routeNameHelper;
        private FeedMessage feed;

        public FeedParser(FeedMessage feed)
        {
            try
            {
                Validate(feed);
            }
            catch (InvalidDataException e)
            {
                Console.WriteLine(e.Message.ToString());
            }
            
            string baseDir = AppContext.BaseDirectory;
            string rawDirPath = Path.Combine(baseDir, "..", "..", "..", "data", "direction.csv");
            string rawRoutePath = Path.Combine(baseDir, "..", "..", "..", "data", "routes.csv");
            string cleanDirPath = Path.GetFullPath(rawDirPath);
            string cleanRoutePath = Path.GetFullPath(rawRoutePath);
            directionHelper = new DirectionHelper(cleanDirPath);
            routeNameHelper = new RouteNameHelper(cleanRoutePath);
            this.feed = feed;

        }

        Vehicle processEntityToVehicle(FeedEntity entity)
        {
            var Id = entity.Vehicle.Vehicle.Id;
            var routeNumber = routeNameHelper.getRouteName(entity.Vehicle.Trip.RouteId); 
            var direction = directionHelper.getDirection(entity.Vehicle.Trip.RouteId, entity.Vehicle.Trip.DirectionId);
            var lastReported = FeedTimeToDateTime(entity.Vehicle.Timestamp);
            var latitude = entity.Vehicle.Position.Latitude;
            var longitude = entity.Vehicle.Position.Longitude;
            return new Vehicle(Id, routeNumber, direction, lastReported, latitude, longitude);
        }

        public DateTime FeedTimeToDateTime(ulong feedTime)
        {
            return DateTimeOffset.FromUnixTimeSeconds((long)feedTime).DateTime;
        }

        //Filters out unique vehicles by Route and orders by Timestamp
        public List<Vehicle> getVehicles(string route) {
            List<Vehicle> vehicles = new List<Vehicle>();
            var routeID = routeNameHelper.getRouteID(route);

            foreach (var entity in feed.Entities)
            {
                //check routeName
                if (entity.Vehicle.Trip.RouteId == routeID)
                {
                    vehicles.Add(processEntityToVehicle(entity));
                }
            }

            vehicles = vehicles
                .OrderBy(entry => entry.LastReported)
                .DistinctBy( entry => entry.VehicleID )
                .ToList();

            return vehicles;
        }

        void Validate(FeedMessage feed)
        {
            if (feed.Header == null)
                throw new InvalidDataException("Transit data is invalid: Missing Header");
            else if (feed.Entities.Count == 0)
                throw new InvalidDataException("There is no real-time information available");
        }

    }
}
