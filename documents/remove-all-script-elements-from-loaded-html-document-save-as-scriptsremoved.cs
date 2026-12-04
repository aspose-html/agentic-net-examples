// Remove all script elements from a loaded HTML document and save as scriptsRemoved.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "scriptsRemoved.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title><script>alert('Hello');</script></head><body><h1>Welcome</h1><script src='example.js'></script></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all script elements
            Aspose.Html.Collections.HTMLCollection scripts = document.GetElementsByTagName("script");

            // Iterate safely and remove
            for (int i = scripts.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Element script = scripts[i];
                if (script.ParentNode != null)
                {
                    script.ParentNode.RemoveChild(script);
                }
            }

            // Save document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}