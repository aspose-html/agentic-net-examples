// Implement Basic authentication in CredentialHandler using NetworkCredential with username and password.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
                network.MessageHandlers.Add(new BasicAuthHandler());

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com", configuration))
                {
                    string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                    if (!string.IsNullOrEmpty(html) && html.Contains("Example Domain"))
                    {
                        Console.WriteLine("Page loaded with authentication.");
                    }
                    else
                    {
                        Console.WriteLine("Page loaded.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    class BasicAuthHandler : Aspose.Html.Net.MessageHandler
    {
        private readonly System.Net.NetworkCredential _credential;

        public BasicAuthHandler()
        {
            _credential = new System.Net.NetworkCredential("user", "pass", "");
        }

        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            context.Request.Credentials = _credential;
            Next(context);
        }
    }
}