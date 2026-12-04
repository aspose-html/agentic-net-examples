// Perform an HTTP GET request to retrieve JSON data from an API endpoint and store the response.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string url = "https://jsonplaceholder.typicode.com/todos/1";
            var document = new Aspose.Html.HTMLDocument();
            var requestUrl = new Aspose.Html.Url(url);
            var request = new Aspose.Html.Net.RequestMessage(requestUrl);
            var response = document.Context.Network.Send(request);
            if (!response.IsSuccess)
            {
                System.Console.WriteLine("HTTP GET request failed.");
                return;
            }
            var contentBytes = response.Content.ReadAsByteArray();
            var json = System.Text.Encoding.UTF8.GetString(contentBytes);
            System.Console.WriteLine("Received JSON:");
            System.Console.WriteLine(json);
            string outputPath = "response.json";
            System.IO.File.WriteAllText(outputPath, json);
            System.Console.WriteLine("Response saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}