// Set the Referer header in RequestMessage before sending the request.

using System;

public class RefererHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Headers["Referer"] = "https://myreferer.com";
        Next(context);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new RefererHandler());

            string url = "https://example.com";
            string outputPath = "output.html";

            using (var document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                document.Save(outputPath);
            }

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}