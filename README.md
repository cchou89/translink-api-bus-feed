# Translink API Bus Feed

## Overview
Bus Location Feed App Using the GTFS-Realtime API

## Setup
- Clone the repo
- Set the environmental variables to API_KEY = [your api key here]
  - Environment variables should be set either in launchsettings.json or command line
- API Key can be obtained by registering here:
- https://www.translink.ca/about-us/doing-business-with-translink/app-developer-resources/register

##Technologies and Frameworks
- C#
- .NET 11
- GTFS-Realtime Bindings
- NUnit
- protbuf-net

## Prerequisites
-	.NET 11 SDK
-	Valid TransLink API key

The Test:
- Sends a GET request to the TransLink real-time API.
- Validates HTTP 200 response.
- Decode the binary response as a GTFS-Real-time protocol buffer.
- Filters vehicle positions for Route 99.
- Removes duplicate vehicle IDs.
- Verifies that vehicle IDs are unique.
- Displays vehicle ID, route, direction, timestamp, latitude, longitude.
	
## Run
The app takes command line arguments to find buses by route names.

- To run the app, type the following in command line:

  `dotnet run [enter bus number here]`

- To run the test:

  `dotnet test`

## Test Coverage

The automated test covers:
- API availability
-	HTTP response status
-	GTFS-Real-time Protocol Validity
  -	Feed/header validity 
-	Route 99 filtering
  -	Unique vehicle IDs
-Exception handling
  -Missing or incorrect API
  -Invalid GTFS

## Assumptions / Known Issues
- GTFS-Realtime bindings 

- The app uses static data from Translink GTFS, which is updated periodically.
Static data files can be found here:

https://www.translink.ca/about-us/doing-business-with-translink/app-developer-resources/gtfs/gtfs-data



Disclaimer:
Route and arrival data used in this product or service is provided by permission of TransLink. TransLink assumes no responsibility for the accuracy or currency of the Data used in this product or service. 
