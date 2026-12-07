using MspJson.AMF;
using System;
using System.Threading.Tasks;
using MspJson.Extensions;
using MspJson.Utils;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.Models;
using System.Net;
using Titanium.Web.Proxy.EventArguments;
using System.Net.Http;
using MspJson.AMF.Checksum;
using System.Security.Cryptography;
using System.Text;

namespace MspJson
{
    public class Program
    {

        private static ProxyServer proxyServer;

        static void Main(string[] args = null)
        {
            Console.Title = "MspJson | Checksum Testing 2024";
            MainAsync(args).GetAwaiter().GetResult();
        }

        private static void CloseProxyServer()
        {
            proxyServer.BeforeRequest -= ProxyServer_BeforeRequest;
            proxyServer.BeforeResponse -= ProxyServer_BeforeResponse;
            proxyServer.Stop();
            proxyServer.DisableAllSystemProxies();
        }

        private static async Task ProxyServer_BeforeRequest(object sender, SessionEventArgs sess)
        {
            try
            {
                if(!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx") && sess.HttpClient.Request.Method.ToLower() != HttpMethod.Options.Method.ToLower())
                    return;

                // Just save the request all the time, but initalize UserData as a Dictionary to grab the right data for the right api
                if (sess.HttpClient.UserData == null && sess.HttpClient.Request.ContentType.ToLower() == "application/x-amf")
                {
                    sess.HttpClient.UserData = new DesouAMFClient(await sess.GetRequestBody());
                    Console.WriteLine("Initialized user data thingy");
                }
                else
                    Console.WriteLine("UserData is not null which means the data is always here per request");
            }
            catch(Exception) { }
        }

        private static async Task ProxyServer_BeforeResponse(object sender, SessionEventArgs sess)
        {
            try
            {
                if(!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx") && sess.HttpClient.Request.Method.ToLower() != HttpMethod.Options.Method.ToLower())
                    return;

                string AMFMethod = sess.HttpClient.Request.Url.GetAMFMethod();

                switch (AMFMethod)
                {
                    case "MovieStarPlanet.WebService.User.AMFUserServiceWeb.Login":
                        var amfClient = new DesouAMFClient(await sess.GetResponseBody());
                        var sumJson = amfClient.DecodeToJsonObj(new FluorineFxConverter());

                        if((string)sumJson["loginStatus"]["status"] == "Success")
                        {
                            Console.WriteLine("Found success status, attempting to login as moderator...");

                            //sumJson["loginStatus"]["status"] = "InvalidCredentials";
                            //sumJson["loginStatus"]["statusDetails"] = "eui3hfiu3oa";
                            //sumJson["loginStatus"]["actor"]["Moderator"] = 3;
                            //sumJson["loginStatus"]["purchaseTypeId"] = 1;
                            sumJson["loginStatus"]["actor"]["MembershipTimeoutDate"] = new DateTime(2100, 1, 1).ToUniversalTime();
                            sumJson["loginStatus"]["actor"]["VipTier"] = 1;
                            //sumJson["hDetails"] = Hex.FromArray(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes($"wiurh2i{(string)sumJson["loginStatus"]["actor"]["ActorId"]}")));
                            sumJson["hash"] = Hex.FromArray(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes($"idu!2*;dSuccess{(string)sumJson["loginStatus"]["actor"]["ActorId"]}{(string)sumJson["loginStatus"]["actor"]["Moderator"]}{(string)sumJson["loginStatus"]["actor"]["Money"]}{(string)sumJson["loginStatus"]["actor"]["Diamonds"]}{(string)sumJson["loginStatus"]["actor"]["Fame"]}{(string)sumJson["loginStatus"]["actor"]["Level"]}")));

                            //sumJson["loginStatus"]["status"] = "LockedUntil";
                            //sumJson["loginStatus"]["statusDetails"] = $"{(long)(new DateTime(2100, 1, 1).ToUniversalTime() - DateTime.UtcNow).TotalSeconds}|You have been locked for being inappropriate to other players in-game.|{(string)sumJson["loginStatus"]["actor"]["IsExtra"]}";

                            //amfClient.AddHeader("RequestPersistentHeader", true, new ASObject { { "name", "DSId" }, { "mustUnderstand", false }, { "data", UUID.GenerateKey(new Random().Next(0, 999999999).ToString()) } });
                            //amfClient.AddHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { sumJson }));

                            amfClient.UpdateHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { sumJson }));
                            //File.WriteAllText($"tester_{new Random().Next(0, 10000)}_3.txt", Base64.Encode(amfClient.EncodeFromJsonObj(sumJson, AMFEnums.RemotingType.Response)));
                            sess.SetResponseBody(amfClient.EncodeFromJsonObj(sumJson, AMFEnums.RemotingType.Response));
                            //sess.SetResponseBody(Helpers.JSON2AMF(sumJson, AMFEnums.EncodingVersion.AMF3, "/1/onResult", null, new List<AMFHeader>() { { new AMFHeader("RequestPersistentHeader", true, new ASObject { { "name", "DSId" }, { "mustUnderstand", false }, { "data", UUID.GenerateKey(new Random().Next(0, 999999999).ToString()) } }) }, { new AMFHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { sumJson })) } }.ToArray()));
                            Console.WriteLine($"Updated login status from Success to {(string)sumJson["loginStatus"]["status"]}");
                        }
                        else
                            Console.WriteLine($"Detected loginStatus => {(string)sumJson["loginStatus"]["status"]}");

                        break;

                    case "MovieStarPlanet.WebService.UserSession.AMFUserSessionService.LoadActorDetailsExtended":
                        amfClient = new DesouAMFClient(await sess.GetResponseBody());
                        sumJson = amfClient.DecodeToJsonObj(new FluorineFxConverter());
                        var requestTicket = ((DesouAMFClient)sess.HttpClient.UserData).DecodeToJsonObj()[0]["Ticket"].ToString();

                        //sumJson["Details"]["Moderator"] = 3;
                        sumJson["Details"]["MembershipTimeoutDate"] = new DateTime(2100, 1, 1).ToUniversalTime();
                        sumJson["Details"]["VipTier"] = 1;
                        amfClient.UpdateHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { new TicketHeader(requestTicket), sumJson }));
                        sess.SetResponseBody(amfClient.EncodeFromJsonObj(sumJson, AMFEnums.RemotingType.Response));
                        break;

                    case "MovieStarPlanet.WebService.UserSession.AMFUserSessionService.GetActorEmail":
                        amfClient = new DesouAMFClient(await sess.GetResponseBody());
                        sumJson = amfClient.DecodeToJsonObj(new FluorineFxConverter());
                        requestTicket = ((DesouAMFClient)sess.HttpClient.UserData).DecodeToJsonObj()[0]["Ticket"].ToString();

                        sumJson["Email"] = "test.mail@no-mail.co.uk";
                        sumJson["EmailValidated"] = 2;
                        sumJson["EmailSettings"] = 0;

                        amfClient.UpdateHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { new TicketHeader(requestTicket), sumJson }));
                        sess.SetResponseBody(amfClient.EncodeFromJsonObj(sumJson, AMFEnums.RemotingType.Response));
                        break;

                    default:
                        Console.WriteLine($"Detected API => {AMFMethod}");
                        break;
                }

                await Task.CompletedTask;
            }
            catch(Exception) { }
        }

        private static async Task MainAsync(string[] args = null)
        {

            proxyServer = new ProxyServer(true)
            {
                ForwardToUpstreamGateway = true
            };

            proxyServer.DisableAllSystemProxies();

            proxyServer.BeforeRequest += ProxyServer_BeforeRequest;
            proxyServer.BeforeResponse += ProxyServer_BeforeResponse;
            var explicitEndPoint = new ExplicitProxyEndPoint(IPAddress.Any, 8003, true);
            proxyServer.AddEndPoint(explicitEndPoint);
            proxyServer.Start();

            proxyServer.SetAsSystemHttpProxy(explicitEndPoint);
            proxyServer.SetAsSystemHttpsProxy(explicitEndPoint);

            Console.WriteLine("Listening for login response...");

            //var sumData = new object[] { new { TicketGenerator.GenerateHeader("US,1,28372347242,2222-22-22T00:00:00Z,sdfsdfsdfsdfss==,").Ticket, anyAttribute = "" }, "pctest", "loc1337", new object[] { 1920196384 }, null, null, "MSP1-Standalone:XXXXXX", new ASObject() { { "TestKey1", "TestValue111" }, { "TestKey2" , "TestValue 222" } }, new DateTime(2020, 1, 23).ToUniversalTime(), new ArrayCollection() { "test1", "test2", true, false } };
            /*var sumData = Helpers.GetRawAMFBody(Base64.DecodeToByteArray(File.ReadAllText("../../testRes.txt")).ToArray());
            Console.WriteLine($"{sumData} | {sumData.GetType()}");

            var sumJson = Helpers.AMF2JSON(Base64.DecodeToByteArray(File.ReadAllText("../../testRes.txt")).ToArray(), false, new FluorineFxConverter());
            //var sumJson = JsonConvert.SerializeObject(sumData, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore, Converters = new List<JsonConverter>() { new FluorineFxConverter() } });
            Console.WriteLine(sumJson);

            ChecksumCalculator calc = new ChecksumCalculator();
            Console.WriteLine($"Normal Checksum => {calc.createChecksum(new object[] { sumData })}");
            Console.WriteLine($"JSON Checksum => {calc.createChecksum(new object[] { sumJson.ToJsonObject() })}");

            AMFMessage message = new AMFMessage(3);
            message.AddHeader(new AMFHeader("sessionID", false, "N2RjMGJkMmMyYjNmYjYyZjZjYmVjYmI5NTVhY2Y4YWI3ZjJkZjdiYjdhYjI2Yg=="));
            message.AddHeader(new AMFHeader("id", false, calc.createChecksum(new object[] { sumData })));
            message.AddHeader(new AMFHeader("needClassName", false, true));
            message.AddBody(new AMFBody("MovieStarPlanet.WebService.User.AMFUserServiceWeb.Login", "/1", new object[] { sumData }));

            var amfBytesJson = Helpers.JSON2AMF(sumJson.ToJsonObject());
            var stream = new MemoryStream();
            AMFSerializer serial = new AMFSerializer(stream);
            serial.WriteMessage(message);
            serial.Flush();
            File.WriteAllText($"tester{new Random().Next(0, 10000)}.txt", Base64.Encode(stream.ToArray()));
            File.WriteAllText($"tester_{new Random().Next(0, 10000)}_2.txt", Base64.Encode(amfBytesJson));*/

            /*var sumHeaders = Helpers.GetAMFHeaders(Base64.DecodeToByteArray(File.ReadAllText("../../testRes.txt")).ToArray());
            var sumData = Helpers.GetRawAMFBody(Base64.DecodeToByteArray(File.ReadAllText("../../testRes.txt")).ToArray());
            var sumJson = Helpers.AMF2JSON(Base64.DecodeToByteArray(File.ReadAllText("../../testRes.txt")).ToArray(), false, new FluorineFxConverter());
            Console.WriteLine(sumJson);
            var amfBytesJson = Helpers.JSON2AMF(sumJson.ToJsonObject(), 3, "/1/onResult", null, new List<AMFHeader>() { { new AMFHeader("RequestPersistentHeader", true, new ASObject() { { "name", "DSId" }, { "mustUnderstand", false }, { "data", UUID.GenerateKey(new Random().Next(0, 999999999).ToString()) } }) }, { new AMFHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { sumJson.ToJsonObject() })) } }.ToArray());

            Console.WriteLine($"ChecksumFromRawFile => {new ChecksumCalculator().createChecksum(new object[] { sumData })}");
            Console.WriteLine($"ChecksumFromFile => {sumHeaders[1].Content}");

            File.WriteAllText($"tester_{new Random().Next(0, 10000)}_3.txt", Base64.Encode(amfBytesJson));*/

            /*using(WebClient c = new WebClient())
            {
                c.Headers[HttpRequestHeader.Host] = "ws-us.mspapis.com";
                c.Headers[HttpRequestHeader.Accept] = "text/xml, application/xml, application/xhtml+xml, text/html;q=0.9, text/plain;q=0.8, text/css, image/png, image/jpeg, image/gif;q=0.8, application/x-shockwave-flash, video/mp4;q=0.9, flv-application/octet-stream;q=0.8, video/x-flv;q=0.7, audio/mp4, application/futuresplash, *//**;q=0.5, application/x-mpegURL";
                c.Headers[HttpRequestHeader.AcceptEncoding] = "gzip,deflate";
                c.Headers[HttpRequestHeader.Host] = $"moviestarplanet{EndpointServers[server]}";
                c.Headers[HttpRequestHeader.UserAgent] = "Mozilla/5.0 (Windows; U; en) AppleWebKit/533.19.4 (KHTML, like Gecko) AdobeAIR/32.0";
                c.Headers[HttpRequestHeader.Referer] = "app:/cache/t1.bin/[[DYNAMIC]]/2";
                c.Headers[HttpRequestHeader.ContentType] = "application/x-amf";
                c.Headers[HttpRequestHeader.Cookie] = "ASP.NET_SessionId=hpemo0oyxx0fuciqgybupd2u";
                c.Headers.Add("x-flash-version", "32,0,0,100");

                await c.UploadDataTaskAsync("https://ws-us.mspapis.com/msp/100.10.62/Gateway.aspx?method=MovieStarPlanet.WebService.User.AMFUserServiceWeb.Login", "POST", stream.ToArray());
            }*/

            await Task.Delay(-1);
            CloseProxyServer();
        }
    }
}
