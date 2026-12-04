// Insert a NetworkDisabledMessageHandler at the pipeline start to allow only the file protocol.

using System;
using System.IO;

class NetworkDisabledMessageHandler : Aspose.Html.Net.MessageHandler
{
    public NetworkDisabledMessageHandler()
    {
        Filters.Add(new Aspose.Html.Net.MessageFilters.ProtocolMessageFilter("file"));
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><h1>Sample</h1></body></html>");
            }

            // Create configuration and network service
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Insert the custom message handler at the start of the pipeline
            network.MessageHandlers.Insert(0, new NetworkDisabledMessageHandler());

            // Load the document using the file protocol
            string fileUri = new Uri(Path.GetFullPath(inputPath)).AbsoluteUri;
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(fileUri);
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Save the document to verify loading succeeded
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}