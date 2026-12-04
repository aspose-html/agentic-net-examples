// Use the Configuration object to apply a custom schema handler for the data protocol across multiple conversions.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class CustomSchemaMessageFilter : Aspose.Html.Net.MessageFilter
{
    private readonly string _schema;
    public CustomSchemaMessageFilter(string schema) { _schema = schema; }
    public override bool Match(Aspose.Html.Net.INetworkOperationContext context)
    {
        return string.Equals(_schema, context.Request.RequestUri.Protocol.TrimEnd(':'), StringComparison.OrdinalIgnoreCase);
    }
}

abstract class CustomSchemaMessageHandler : Aspose.Html.Net.MessageHandler
{
    protected CustomSchemaMessageHandler(string schema)
    {
        Filters.Add(new CustomSchemaMessageFilter(schema));
    }
}

class DataProtocolHandler : CustomSchemaMessageHandler
{
    public DataProtocolHandler() : base("data") { }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Headers["X-Custom-Data"] = Guid.NewGuid().ToString();
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML files
            string inputPath1 = "input1.html";
            string inputPath2 = "input2.html";
            string outputPath1 = "output1.pdf";
            string outputPath2 = "output2.pdf";

            string htmlContent1 = "<html><body><h1>Sample 1</h1><img src=\"data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=\" /></body></html>";
            string htmlContent2 = "<html><body><h1>Sample 2</h1><p>Another page using data protocol.</p></body></html>";

            File.WriteAllText(inputPath1, htmlContent1);
            File.WriteAllText(inputPath2, htmlContent2);

            // Create configuration and add custom handler for "data" protocol
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new DataProtocolHandler());

            // Perform first conversion
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath1, configuration, new Aspose.Html.Saving.PdfSaveOptions(), outputPath1);
            Console.WriteLine($"Converted '{inputPath1}' to PDF at '{outputPath1}'.");

            // Perform second conversion
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath2, configuration, new Aspose.Html.Saving.PdfSaveOptions(), outputPath2);
            Console.WriteLine($"Converted '{inputPath2}' to PDF at '{outputPath2}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}