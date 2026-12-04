// Create a Configuration, add a one‑second TimeoutMessageHandler, and load an HTML file.

using System;
using System.IO;

public sealed class OneSecondTimeoutHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = System.TimeSpan.FromSeconds(1);
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare a minimal HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose.HTML!</p></body></html>");
            }

            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Add the timeout handler (1 second)
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new OneSecondTimeoutHandler());

            // Load the HTML document using the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration);

            Console.WriteLine("HTML document loaded successfully. Title: " + document.Title);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}