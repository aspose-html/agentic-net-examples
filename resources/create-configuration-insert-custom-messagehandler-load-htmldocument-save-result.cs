// Create a Configuration, insert a custom MessageHandler, load an HTMLDocument, and save the result.

using System;

public class TimeLoggerMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        context.Response.Headers["X-Custom-Header"] = "Logged";
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare data directory
            string dataDir = System.IO.Path.Combine(System.Environment.CurrentDirectory, "Data");
            System.IO.Directory.CreateDirectory(dataDir);

            // Create a minimal sample HTML file
            string inputFile = System.IO.Path.Combine(dataDir, "sample.html");
            if (!System.IO.File.Exists(inputFile))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputFile, sampleHtml);
            }

            // Create configuration and insert custom message handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            Aspose.Html.Net.MessageHandlerCollection handlers = networkService.MessageHandlers;
            handlers.Insert(0, new TimeLoggerMessageHandler());

            // Load HTML document with the custom configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputFile, configuration))
            {
                // Save the document to a new file
                string outputFile = System.IO.Path.Combine(dataDir, "output.html");
                document.Save(outputFile);
                System.Console.WriteLine("Document saved to: " + outputFile);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}