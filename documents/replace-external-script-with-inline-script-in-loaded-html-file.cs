// Replace an external script reference with an inline script in a loaded HTML file and save as inlineScript.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "inlineScript.html";

            // Create a minimal sample HTML file with an external script if it doesn't exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><script src=\"script.js\"></script></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
                File.WriteAllText("script.js", "console.log('External script');");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <script> elements
            var scripts = document.GetElementsByTagName("script");

            // Replace external scripts with inline content
            for (int i = 0; i < scripts.Length; i++)
            {
                var scriptElement = (Aspose.Html.Dom.Element)scripts[i];
                string src = scriptElement.GetAttribute("src");
                if (!string.IsNullOrEmpty(src))
                {
                    // Resolve the script file path relative to the HTML file
                    string scriptPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? string.Empty, src);
                    string scriptContent = File.Exists(scriptPath) ? File.ReadAllText(scriptPath) : string.Empty;

                    // Remove the src attribute and set the inline script content
                    scriptElement.RemoveAttribute("src");
                    ((Aspose.Html.HTMLElement)scriptElement).InnerHTML = scriptContent;
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}