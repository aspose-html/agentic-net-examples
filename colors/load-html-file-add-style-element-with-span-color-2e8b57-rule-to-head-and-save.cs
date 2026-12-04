// Load an HTML file, add a <style> element with rule "span { color:#2E8B57 }" to head, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><span>Hello</span></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Dom.Element head = document.GetElementsByTagName("head")[0];

            // Create a <style> element with the desired CSS rule
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "span { color:#2E8B57 }";

            // Append the <style> element to the <head>
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}