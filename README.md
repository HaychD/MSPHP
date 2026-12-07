# MSPHP

Is a complete recreation of MovieStarPlanet's AMF (Action Message Format) Serialization/Deserialization systems, created by me in PHP.
(I decided to include C# versions + will update later with GO versions. Most likely all no longer work but showing it anyway.)

## Objective

This project is meant to help those who have problems coming up with tool ideas for MSP. It can also help people who don't really understand how MSP's checksum etc works. One script is for converting JSON to AMF, and the other is for converting AMF to JSON.

## Project Example

This project was initally created to help with making a debugger specifically for MSP. This debugger was to allow you to capture traffic, read & write data of requests sent to/from the game. It sent HTTP requests to a web server that hosts these files listed in the resp to convert edited data from the debugger (which would be sent as a JSON string) to AMF. The bytes of the AMF data is then replaced with the already incoming data to/from MSP, allowing exploits to be found or to have fun with visuals only the one player can see.

## Known Issue(s)

- JSON reference looping complications (As to current knowledge is unfixable in PHP)
- Unsure if ALL APIs from MSP work for this project, but is known to work for quite a lot so far
- Checksum currently may not have ArrayCollection support
