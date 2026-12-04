// Instantiate HTMLDocument with a URL, append a script element, and prevent execution using sandboxing.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Configure sandbox to disable script execution
                var configuration = new Aspose.Html.Configuration();
                configuration.Security = Aspose.Html.Sandbox.None;

                // Load HTML document from a URL with the sandbox configuration
                var url = "https://example.com";
                using (var document = new Aspose.Html.HTMLDocument(url, configuration))
                {
                    // Create a script element
                    var script = (Aspose.Html.HTMLElement)document.CreateElement("script");
                    script.TextContent = "alert('Hello from script');";

                    // Append the script element to the body
                    var bodyCollection = document.GetElementsByTagName("body");
                    if (bodyCollection.Length > 0)
                    {
                        var body = (Aspose.Html.HTMLElement)bodyCollection[0];
                        body.AppendChild(script);
                    }

                    // Output the resulting HTML
                    var html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                    Console.WriteLine(html);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}