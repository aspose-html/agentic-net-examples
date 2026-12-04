// Enable sandboxing with ScriptsPolicy.Untrusted, load a web page, and verify scripts do not run.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with a script that attempts to modify the body
            string htmlContent = @"<html><head><script>document.body.innerHTML = 'Script ran';</script></head><body>Original</body></html>";
            string tempFile = Path.Combine(Path.GetTempPath(), "sandbox_test.html");
            File.WriteAllText(tempFile, htmlContent);

            // Configure sandbox: do not allow scripts (default is no flags)
            var configuration = new Aspose.Html.Configuration();
            configuration.Security = (Aspose.Html.Sandbox)0; // no sandbox flags enabled

            // Load the HTML document with the sandbox configuration
            using (var document = new Aspose.Html.HTMLDocument(tempFile, configuration))
            {
                // Retrieve the body element
                var bodies = document.GetElementsByTagName("body");
                var bodyElement = bodies.Length > 0 ? bodies[0] as Aspose.Html.HTMLElement : null;

                // Get the inner HTML of the body to verify whether the script ran
                string bodyInnerHtml = bodyElement != null ? bodyElement.InnerHTML : null;
                Console.WriteLine("Body inner HTML: " + bodyInnerHtml);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}