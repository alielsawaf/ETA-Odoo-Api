using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System;

namespace Global.USBToken
{

    public class Serializer
    {
        public string Serialize(JObject request)
        {
            return SerializeToken(request);
        }

        private string SerializeToken(JToken request)
        {
            string serialized = "";
            if (request.Parent is null)
            {
                SerializeToken(request.First);
            }
            else
            {



                if (request.Type == JTokenType.Property)
                {
                    string name = ((JProperty)request).Name.ToUpper();
                    serialized += $"\"{name}\"";
                    foreach (var property in request)
                    {
                        if (property.Type == JTokenType.Object)
                        {
                            serialized += SerializeToken(property);
                        }
                        if (property.Type == JTokenType.Boolean || property.Type == JTokenType.Integer || property.Type == JTokenType.Float || property.Type == JTokenType.String || property.Type == JTokenType.Date)
                        {

                            if (property.Type == JTokenType.Date)
                            {
                                serialized += "\"" + property.Value<DateTime>().ToString("yyyy-MM-ddTHH:mm:ssZ") + "\"";
                            }
                            else if (property.Type == JTokenType.Float)
                            {
                               
                                serialized += "\"" + property.Value<object>() + "\"";
                            }
                            else
                            {
                                
                                serialized += "\"" + property.Value<object>() + "\"";
                            }

                        }
                        if (property.Type == JTokenType.Array)
                        {
                            foreach (var item in property.Children())
                            {
                                serialized += $"\"{((JProperty)request).Name.ToUpper()}\"";
                                if (((JProperty)request).Name.ToUpper() == "REFERENCES")
                                {
                                    serialized += "\"" + item.Value<string>() + "\"";

                                }
                                serialized += SerializeToken(item);
                            }
                        }
                    }
                }
                //// Added to fix "References"
                //if (request.Type == JTokenType.String)
                //{
                //    serialized += JsonConvert.ToString(request.Value<object>());
                //}
            }
            if (request.Type == JTokenType.Object)
            {
                foreach (var property in request.Children())
                {

                    if (property.Type == JTokenType.Object || property.Type == JTokenType.Property)
                    {
                        serialized += SerializeToken(property);
                    }
                }
            }

            return serialized;
        }
    }


    //public class Serializer
    //{
    //    public string Serialize(JObject request)
    //    {
    //        return SerializeToken(request);
    //    }
    //    private string SerializeToken(JToken request)
    //    {
    //        string serialized = "";
    //        if (request.Parent == null)
    //        {
    //            SerializeToken(request.First);
    //        }
    //        else
    //        {
    //            if (request.Type == JTokenType.Property)
    //            {
    //                string name = ((JProperty)request).Name.ToUpper();
    //                serialized += "\"" + name + "\"";
    //                foreach (var property in request)
    //                {
    //                    if (property.Type == JTokenType.Object)
    //                    {
    //                        serialized += SerializeToken(property);
    //                    }
    //                    if (property.Type == JTokenType.Boolean || property.Type == JTokenType.Integer || property.Type == JTokenType.Float || property.Type == JTokenType.Date)
    //                    {
    //                        serialized += "\"" + property.Value<string>() + "\"";
    //                    }
    //                    if (property.Type == JTokenType.String)
    //                    {
    //                        serialized += JsonConvert.ToString(property.Value<string>());
    //                    }
    //                    if (property.Type == JTokenType.Array)
    //                    {
    //                        foreach (var item in property.Children())
    //                        {
    //                            serialized += "\"" + ((JProperty)request).Name.ToUpper() + "\"";
    //                            if (item.Type == JTokenType.Float || item.Type == JTokenType.Integer)
    //                            {
    //                                serialized += "\"" + item.Value<string>() + "\"";

    //                            }
    //                            serialized += SerializeToken(item);
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        if (request.Type == JTokenType.Object)
    //        {
    //            foreach (var property in request.Children())
    //            {
    //                if (property.Type == JTokenType.Object || property.Type == JTokenType.Property)
    //                {
    //                    serialized += SerializeToken(property);
    //                }
    //            }
    //        }
    //        return serialized;
    //    }
    //}
}



