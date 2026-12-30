using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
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
                throw;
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
            var lastReported = DateTimeOffset.FromUnixTimeSeconds((long)entity.Vehicle.Timestamp).DateTime;
            var latitude = entity.Vehicle.Position.Latitude;
            var longitude = entity.Vehicle.Position.Longitude;
            return new Vehicle(Id, routeNumber, direction, lastReported, latitude, longitude);
        }

        //Filters out unique vehicles by Route and orders by Timestamp
        public List<Vehicle> getVehicles(string route) {
            
            List<Vehicle> vehicles = new List<Vehicle>();
            try
            {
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
                    .DistinctBy(entry => entry.VehicleID)
                    .ToList();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message.ToString());
            }

            return vehicles;
        }

        void Validate(FeedMessage feed)
        {
            if (feed.Header == null)
                throw new InvalidDataException("Transit data is invalid: Missing Header");
        }

    }
}
