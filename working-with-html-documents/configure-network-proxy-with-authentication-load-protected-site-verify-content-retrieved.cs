// Configure network proxy with authentication, load a protected site, and verify content is retrieved.

class ProxyAuthHandler : Aspose.Html.Net.MessageHandler
{
    private readonly System.Net.NetworkCredential _credential;
    public ProxyAuthHandler()
    {
        _credential = new System.Net.NetworkCredential("proxyUser", "proxyPass", "DOMAIN");
    }
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Credentials = _credential;
        Next(context);
    }
}
class Program
{
    static void Main()
    {
        try
        {
            var configuration = new Aspose.Html.Configuration();
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new ProxyAuthHandler());

            var request = new Aspose.Html.Net.RequestMessage("https://example.com");
            request.PreAuthenticate = true;

            using (var document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                if (!string.IsNullOrEmpty(html) && html.Contains("Example Domain"))
                {
                    System.Console.WriteLine("Content retrieved successfully.");
                }
                else
                {
                    System.Console.WriteLine("Failed to retrieve expected content.");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}