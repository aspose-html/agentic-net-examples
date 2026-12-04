// Enable Kerberos authentication in CredentialHandler using WindowsIdentity and ticket acquisition mechanisms.

using System;
using System.Net;
using System.Security.Principal;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and obtain network service
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            INetworkService network = configuration.GetService<INetworkService>();
            // Add Kerberos authentication handler
            network.MessageHandlers.Add(new KerberosHandler());

            // Prepare request
            RequestMessage request = new RequestMessage("https://example.com");
            // Load document using the configuration with the custom handler
            using (HTMLDocument document = new HTMLDocument(request, configuration))
            {
                Console.WriteLine("Document title: " + document.Title);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom message handler that enables Kerberos authentication
class KerberosHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Use the current Windows identity to obtain default network credentials (Kerberos)
        WindowsIdentity identity = WindowsIdentity.GetCurrent();
        if (identity != null)
        {
            // DefaultNetworkCredentials will use the current security context (Kerberos)
            context.Request.Credentials = CredentialCache.DefaultNetworkCredentials;
        }
        // Continue processing
        Next(context);
    }
}