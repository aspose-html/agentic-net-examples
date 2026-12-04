// Add a TimeoutMessageHandler after logging handlers to ensure timeout enforcement occurs last.

using System;
using System.Diagnostics;

public sealed class StartLoggingMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Debug.WriteLine("Request started: " + context.Request.RequestUri);
        Next(context);
    }
}

public sealed class StopLoggingMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        Debug.WriteLine("Request finished: " + context.Request.RequestUri);
    }
}

public sealed class TimeoutMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = TimeSpan.FromSeconds(30);
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new StartLoggingMessageHandler());
            networkService.MessageHandlers.Add(new StopLoggingMessageHandler());
            networkService.MessageHandlers.Add(new TimeoutMessageHandler());

            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank", configuration);
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}