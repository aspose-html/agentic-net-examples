// Create a Configuration object and retrieve INetworkService to attach custom authentication handlers.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Retrieve network service
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Attach custom authentication handler
            network.MessageHandlers.Add(new MyAuthHandler());

            // Example request to trigger handler (optional)
            // Here we just demonstrate that the setup completes without error.
            System.Console.WriteLine("Configuration and network service initialized with custom handler.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom message handler to inspect Authorization header
class MyAuthHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Continue processing the request/response chain
        base.Next(context);

        // Retrieve the Authorization header value
        string authValue = context.Request.Headers["Authorization"];

        if (!string.IsNullOrEmpty(authValue))
            System.Console.WriteLine("Authorization header present: " + authValue);
        else
            System.Console.WriteLine("Authorization header missing");
    }
}