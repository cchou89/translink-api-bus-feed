using System;
using System.Collections.Generic;
using System.Text;

namespace TranslinkAPIAutomation.Helpers
{
    public class RouteNameHelper
    {
        private Dictionary<string, string> _routeNames;
        private Dictionary<string, string> _routeIds;

        public RouteNameHelper(string path)
        {
            _routeNames = new Dictionary<string, string>();
            _routeIds = new Dictionary<string, string>();

            StreamReader reader = new StreamReader(path);
            using (reader)
            {
                reader.ReadLine();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(",");

                    string id = parts[5];
                    string routeName = parts[8];
                    string routeType = parts[1];

                    if (routeType != "1")
                    {
                        _routeNames.Add(id, routeName);
                        _routeIds.Add(routeName, id);
                    }
                }
            }
        }

        public string getRouteName(string id)
        {
            if (_routeNames.ContainsKey(id))
            {
                return _routeNames[id];
            }
            else
            {
                throw new ArgumentException($"Route ID '{id}' not found in the route names dictionary.");
            }
        }

        public string getRouteID(string name)
        {
            if(_routeIds.ContainsKey(name))
            {
                return _routeIds[name];
            }
            else
            {
                throw new ArgumentException($"Route name '{name}' not found.");
            }
        }
    }
}
