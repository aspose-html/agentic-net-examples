// Create a document, add a script that alerts a message, enable sandbox, and verify alert is blocked.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare HTML content with a script that shows an alert
            string htmlContent = "<!DOCTYPE html><html><head><script>alert('Sandbox test');</script></head><body><p>Test</p></body></html>";
            string tempFile = Path.Combine(Path.GetTempPath(), "sandbox_test.html");
            File.WriteAllText(tempFile, htmlContent);

            // Configure sandbox to block script execution
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the document with the sandbox configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(tempFile, configuration))
            {
                // Output the document's outer HTML to verify loading succeeded
                string output = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                Console.WriteLine(output);
                // If the sandbox is effective, the alert script is blocked and no dialog appears.
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}