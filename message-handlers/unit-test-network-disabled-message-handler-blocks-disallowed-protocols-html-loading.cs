// Develop a unit test verifying NetworkDisabledMessageHandler blocks disallowed protocols during HTML loading.

using System;
using System.IO;

public sealed class NetworkDisabledMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string requestUri = context.Request.RequestUri == null ? string.Empty : context.Request.RequestUri.ToString();
        if (!string.IsNullOrEmpty(requestUri) && !requestUri.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only local file resources are allowed.");
        }
        this.Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration and register the custom message handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Insert(0, new NetworkDisabledMessageHandler());

            // Test disallowed protocol (HTTP)
            bool disallowedBlocked = false;
            try
            {
                // This will trigger a network request which should be blocked by the handler
                Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument("http://example.com");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Disallowed protocol blocked as expected: " + ex.Message);
                disallowedBlocked = true;
            }

            if (!disallowedBlocked)
            {
                Console.WriteLine("Error: Disallowed protocol was not blocked.");
            }

            // Prepare a minimal local HTML file for allowed test
            string tempFilePath = Path.Combine(Path.GetTempPath(), "local_test.html");
            File.WriteAllText(tempFilePath, "<!DOCTYPE html><html><head><title>Test</title></head><body>Local file</body></html>");

            // Test allowed protocol (file)
            try
            {
                Aspose.Html.HTMLDocument localDoc = new Aspose.Html.HTMLDocument(tempFilePath);
                Console.WriteLine("Allowed file protocol loaded successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Allowed file protocol failed to load: " + ex.Message);
            }
            finally
            {
                // Clean up temporary file
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }

            // Dispose configuration
            configuration.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}