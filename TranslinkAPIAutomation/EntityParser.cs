using System;
using System.Collections.Generic;
using System.Text;
using TransitRealtime;
using TranslinkAPIAutomation.Helpers;

namespace TranslinkAPIAutomation
{
    public class EntityParser
    {
        private DirectionHelper directionHelper;
        private RouteNameHelper routeNameHelper;
        private List<FeedEntity> feedEntities;

        public EntityParser(List<FeedEntity> entities)
        {
            string baseDir = AppContext.BaseDirectory;
            string rawDirPath = Path.Combine(baseDir, "..", "..", "..", "data", "direction.csv");
            string rawRoutePath = Path.Combine(baseDir, "..", "..", "..", "data", "routes.csv");
            string cleanDirPath = Path.GetFullPath(rawDirPath);
            string cleanRoutePath = Path.GetFullPath(rawRoutePath);
            directionHelper = new DirectionHelper(cleanDirPath);
            routeNameHelper = new RouteNameHelper(cleanRoutePath);
            feedEntities = entities;

        }

        public Vehicle processEntityToVehicle(FeedEntity entity)
        {
            var Id = entity.Vehicle.Vehicle.Id;
            var routeNumber = routeNameHelper.getRouteName(entity.Vehicle.Trip.RouteId); 
            var direction = directionHelper.getDirection(entity.Vehicle.Trip.RouteId, entity.Vehicle.Trip.DirectionId);
            var lastReported = DateTimeOffset.FromUnixTimeSeconds((long)entity.Vehicle.Timestamp).DateTime;
            var latitude = entity.Vehicle.Position.Latitude;
            var longitude = entity.Vehicle.Position.Longitude;
            return new Vehicle(Id, routeNumber, direction, lastReported, latitude, longitude);
        }

        //Filters out 
        public List<Vehicle> getVehicles(string route) {
            List<Vehicle> vehicles = new List<Vehicle>();
            var routeID = routeNameHelper.getRouteID(route);

            foreach (var entity in feedEntities)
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
        
    }
}
