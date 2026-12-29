using System;
using System.Collections.Generic;
using System.Text;

namespace TranslinkAPIAutomation.Helpers
{
    internal class DirectionHelper
    {
        private Dictionary<string, string[]> directionMap;

        public DirectionHelper(string path)
        {
            var directionMap = new Dictionary<string, string[]>();
            StreamReader reader = new StreamReader(path);
            using (reader)
            {
                reader.ReadLine();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(",");
                    string id = parts[2];
                    string direction = parts[0];
                    int directionID = int.Parse(parts[1]);

                    if (directionMap.ContainsKey(id))
                    {
                        string[] temp = directionMap.GetValueOrDefault(id);
                        temp[directionID] = direction;
                        directionMap[id] = temp;
                    }
                    else
                    {
                        string[] temp = new string[2];
                        temp[directionID] = direction;
                        directionMap.Add(id, temp);
                    }
                }
            }
            this.directionMap = directionMap;
        }

        public string getDirection(string routeID, uint directionID)
        {
            string[] direction = directionMap[routeID];
            return direction[directionID];
        }
    }
}
