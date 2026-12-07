using FluorineFx.AMF3;
using Newtonsoft.Json;
using MspJson.Extensions;
using MspJson.AMF.Checksum;
using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace MspJson.Utils
{
    public class FluorineFxConverter : JsonConverter
    {

        public override bool CanConvert(Type objectType)
        {
            var _ = new List<Type>() {
                typeof(ByteArray),
                typeof(ArrayCollection),
                typeof(TicketHeader),
                typeof(byte[]),
                typeof(object),
                typeof(string)
            };

            return _.Contains(objectType);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            => null;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            try
            {
                if(value is string)
                {
                    writer.WriteValue(value);
                    return;
                }

                if(value is TicketHeader th)
                {
                    serializer.Serialize(writer, new { th.Ticket, th.anyAttribute });
                    return;
                }
                
                if(value is ByteArray array)
                {
                    writer.WriteValue(Hex.FromArray(array.ToArray()));
                    return;
                }

                if(value is byte[] byteArr)
                {
                    writer.WriteValue(Hex.FromArray(byteArr));
                    return;
                }

                if(value is ArrayCollection collection)
                {
                    serializer.Serialize(writer, collection.ToArray().Append(new { IsArrayCollection = true }));
                    return;
                }
                
                if (!(value is string))
                    if(!(((dynamic)value)?.Ticket is null))
                    {
                        serializer.Serialize(writer, new { ((dynamic)value).Ticket, ((dynamic)value).anyAttribute });
                        return;
                    }
            }
            catch (Exception) { }
        }

    }
}
