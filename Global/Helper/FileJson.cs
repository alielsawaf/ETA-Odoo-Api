using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

public class FileJson
{

    public static string ReadFileEmbeded(string Path)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = Path;
        string script = "";
        using (Stream stream = assembly.GetManifestResourceStream(resourceName))
        using (StreamReader reader = new StreamReader(stream))
        {
            script += reader.ReadToEnd();

        }
        return script;
    }
    public static List<T> ReadJsonToList<T>(string json)
    {
        try
        {
            if (string.IsNullOrEmpty(json)) return null;

            return JsonConvert.DeserializeObject<List<T>>(json);

        }
        catch (Exception )
        {
            //Msg.Alart(AlartType.Error, ex.Message);
            return null;
        }
    }
    public static T ReadJsonToClass<T>(string json) where T : class
    {
        try
        {
            return JsonConvert.DeserializeObject<T>(json);

        }
        catch (Exception )
        {
            //Msg.Alart(AlartType.Error, ex.Message);
            return null;
        }
    }

    public static List<T> ConvertEmbaddedFileToList<T>(string path)
    {
        var file = ReadFileEmbeded(path);
        return ReadJsonToList<T>(file);
    }

    public static void WriteFileJson(object file, string Path)
    {
        string RootInvoices = JsonConvert.SerializeObject(file);
        string jsonFormatted = JValue.Parse(RootInvoices).ToString(Formatting.Indented);
        File.WriteAllText($"{Path}.json", jsonFormatted);
    }
}

