// Configure sandbox to limit script execution count, load a page with many scripts, and monitor limits.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and enable script sandboxing
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Optionally limit script execution time
            Aspose.Html.Services.IRuntimeService runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            if (runtimeService != null)
            {
                runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(2);
            }

            // Prepare a sample HTML file with multiple scripts
            string htmlContent = "<html><head>" +
                                 "<script>while(true){};</script>" +
                                 "<script>console.log('script 2');</script>" +
                                 "</head><body><p>Sample content</p></body></html>";
            string tempFilePath = Path.Combine(Path.GetTempPath(), "sample_with_scripts.html");
            File.WriteAllText(tempFilePath, htmlContent);

            // Load the HTML document with the configured sandbox
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(tempFilePath, configuration))
            {
                string text = document.DocumentElement != null ? document.DocumentElement.TextContent : string.Empty;
                Console.WriteLine("Document text content:");
                Console.WriteLine(text);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}