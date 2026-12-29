using System;
using System.Collections.Generic;
using System.Text;
using TransitRealtime;

namespace TranslinkAPIAutomation.Model
{
    public class Vehicle
    {
        public string VehicleID { get; set; }
        public string RouteNumber { get; set; }
        public string? Direction { get; set; }
        public DateTime LastReported { get; set; }
        public float CoordsLong { get; set; }
        public float CoordsLat { get; set; }

        public Vehicle(string id, string route, string direction, DateTime date, float longitude, float latitude) 
        {
            VehicleID = id;
            RouteNumber = route;
            Direction   = direction;
            LastReported = date;
            CoordsLat = latitude;
            CoordsLong = longitude;
        }

        public void printEntry()
        {
            Console.WriteLine($"{"Vehicle ID:",-18} {VehicleID,28}");
            Console.WriteLine($"{"Route Number:",-18} {RouteNumber,28}");
            Console.WriteLine($"{"Direction: ",-18} {Direction,28}");
            Console.WriteLine($"{"Last reported: ",-18} {LastReported}");
            Console.WriteLine($"{"GPS Coordinates: ",-18} Lat:{CoordsLat} Lon:{CoordsLong}\n");
        }
    }
}