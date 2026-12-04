// Create a custom message handler that logs request URLs and execution times for each HTTP call.

using System;
using System.Diagnostics;

public sealed class CustomMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        DateTime startTime = DateTime.UtcNow;
        Next(context);
        DateTime endTime = DateTime.UtcNow;
        TimeSpan elapsed = endTime - startTime;
        Debug.WriteLine("Request: " + context.Request.RequestUri);
        Debug.WriteLine("Start: " + startTime.ToString("O"));
        Debug.WriteLine("End: " + endTime.ToString("O"));
        Debug.WriteLine("Elapsed: " + elapsed.TotalMilliseconds + " ms");
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get network service and add custom message handler
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new CustomMessageHandler());

            // Load a document (example URL)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com", configuration);

            // Save the document to a local file
            document.Save("output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}