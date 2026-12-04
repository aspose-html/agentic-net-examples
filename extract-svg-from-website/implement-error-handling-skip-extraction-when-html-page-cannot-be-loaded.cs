// Implement error handling to skip extraction when the HTML page cannot be loaded.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
            request.Timeout = System.TimeSpan.FromSeconds(10);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request);
            Aspose.Html.HTMLElement body = document.Body;
            string content = body.TextContent;
            System.Console.WriteLine(content);
        }
        catch (System.Exception ex)
        {
            if (ex.Message.Contains("cannot be loaded") || ex.Message.Contains("timed out") || ex.Message.Contains("404"))
            {
                System.Console.WriteLine("Failed to load the HTML page. Skipping extraction.");
            }
            else
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}