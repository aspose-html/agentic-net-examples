// Develop a custom schema handler for the myproto protocol and register it in the message handlers collection.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get network service
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Register custom handler for "myproto"
            network.MessageHandlers.Add(new MyProtoHandler("myproto"));

            Console.WriteLine("Custom schema handler registered successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Filter that matches the custom protocol
class CustomSchemaMessageFilter : Aspose.Html.Net.MessageFilter
{
    private readonly string schema;

    public CustomSchemaMessageFilter(string schema)
    {
        this.schema = schema;
    }

    public override bool Match(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Protocol includes a trailing colon, trim it for comparison
        return string.Equals(schema, context.Request.RequestUri.Protocol.TrimEnd(':'));
    }
}

// Abstract handler that adds the filter
abstract class CustomSchemaMessageHandler : Aspose.Html.Net.MessageHandler
{
    protected CustomSchemaMessageHandler(string schema)
    {
        Filters.Add(new CustomSchemaMessageFilter(schema));
    }
}

// Concrete handler that adds a custom header
class MyProtoHandler : CustomSchemaMessageHandler
{
    public MyProtoHandler(string schema) : base(schema) { }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Add a custom header to the request
        context.Request.Headers["X-MyProto-Id"] = Guid.NewGuid().ToString();

        // Continue processing the request
        Next(context);
    }
}