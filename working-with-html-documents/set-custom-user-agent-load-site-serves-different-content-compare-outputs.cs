// Set custom user agent, load a site that serves different content, and compare outputs.

using System;
using System.IO;
using Aspose.Html.Net;

class UserAgentHandler : Aspose.Html.Net.MessageHandler
{
    private readonly string _userAgent;

    public UserAgentHandler(string userAgent)
    {
        _userAgent = userAgent;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Headers["User-Agent"] = _userAgent;
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            string outputPath1 = "output_default.html";
            string outputPath2 = "output_custom.html";

            // Load with default user agent
            using (Aspose.Html.Configuration configDefault = new Aspose.Html.Configuration())
            {
                using (Aspose.Html.HTMLDocument docDefault = new Aspose.Html.HTMLDocument(url, configDefault))
                {
                    docDefault.Save(outputPath1);
                }
            }

            // Load with custom user agent
            using (Aspose.Html.Configuration configCustom = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.INetworkService network = configCustom.GetService<Aspose.Html.Services.INetworkService>();
                network.MessageHandlers.Add(new UserAgentHandler("CustomAgent/1.0"));
                using (Aspose.Html.HTMLDocument docCustom = new Aspose.Html.HTMLDocument(url, configCustom))
                {
                    docCustom.Save(outputPath2);
                }
            }

            // Compare outputs
            string contentDefault = File.ReadAllText(outputPath1);
            string contentCustom = File.ReadAllText(outputPath2);

            bool areEqual = string.Equals(contentDefault, contentCustom, StringComparison.Ordinal);
            Console.WriteLine("Outputs are {0}.", areEqual ? "identical" : "different");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}