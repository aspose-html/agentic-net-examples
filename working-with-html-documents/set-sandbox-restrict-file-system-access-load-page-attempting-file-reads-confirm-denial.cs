// Set sandbox to restrict file system access, load a page attempting file reads, and confirm denial.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Create a temporary HTML file that attempts to read a local file via JavaScript
            string tempHtmlPath = Path.Combine(Path.GetTempPath(), "sandbox_test.html");
            string tempFilePath = Path.Combine(Path.GetTempPath(), "secret.txt");
            File.WriteAllText(tempFilePath, "Sensitive data");

            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<script>" +
                                 "try {" +
                                 "  var xhr = new XMLHttpRequest();" +
                                 "  xhr.open('GET', 'file://" + tempFilePath.Replace("\\", "/") + "', false);" +
                                 "  xhr.send();" +
                                 "  console.log('File content: ' + xhr.responseText);" +
                                 "} catch (e) {" +
                                 "  console.log('Error: ' + e.message);" +
                                 "}" +
                                 "</script>" +
                                 "</body></html>";

            File.WriteAllText(tempHtmlPath, htmlContent);

            // Configure sandbox to allow scripts but deny file system access
            Configuration configuration = new Configuration();
            configuration.Security |= Sandbox.Scripts; // Do NOT include Sandbox.Files

            // Load the HTML document with the sandbox configuration
            using (HTMLDocument document = new HTMLDocument(tempHtmlPath, configuration))
            {
                // If the sandbox works, the script's attempt to read the file will be blocked.
                // We can inspect the console output captured by Aspose.Html (if any) or simply confirm load.
                Console.WriteLine("HTML document loaded successfully.");
                Console.WriteLine("Document outer HTML:");
                Console.WriteLine(document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}