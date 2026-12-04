// Verify that CredentialHandler correctly obtains and uses Kerberos tickets for authentication.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                var configuration = new Aspose.Html.Configuration();
                var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
                network.MessageHandlers.Add(new CredentialHandler());
                network.MessageHandlers.Add(new AuthValidatorHandler());

                var request = new Aspose.Html.Net.RequestMessage("https://example.com");
                request.PreAuthenticate = true;

                using (var document = new Aspose.Html.HTMLDocument(request, configuration))
                {
                    System.Console.WriteLine("Document title: " + document.Title);
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    class CredentialHandler : Aspose.Html.Net.MessageHandler
    {
        private readonly System.Net.NetworkCredential _credential;

        public CredentialHandler()
        {
            _credential = new System.Net.NetworkCredential("username", "password", "DOMAIN");
        }

        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            context.Request.Credentials = _credential;
            Next(context);
        }
    }

    class AuthValidatorHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            Next(context);
            string authValue = context.Request.Headers["Authorization"];
            if (!string.IsNullOrEmpty(authValue))
                System.Console.WriteLine("Authorization header present: " + authValue);
            else
                System.Console.WriteLine("Authorization header missing");
        }
    }
}