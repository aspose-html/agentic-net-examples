// Configure TemplateLoadOptions to ignore script tags during template loading for security purposes.

using System;

namespace AsposeHtmlTemplateLoadExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Create a sample HTML file containing a script tag
                string htmlPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "sample.html");
                string htmlContent = "<html><head><script>alert('test');</script></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, htmlContent);

                // Configure sandbox to block script execution
                Aspose.Html.Configuration config = new Aspose.Html.Configuration();
                config.Security |= Aspose.Html.Sandbox.Scripts;

                // TemplateLoadOptions (only NamesAreCaseSensitive is available)
                Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
                loadOptions.NamesAreCaseSensitive = false;

                // Load the HTML document with the security configuration
                using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlPath, config))
                {
                    string output = doc.DocumentElement != null ? doc.DocumentElement.OuterHTML : string.Empty;
                    Console.WriteLine(output);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}