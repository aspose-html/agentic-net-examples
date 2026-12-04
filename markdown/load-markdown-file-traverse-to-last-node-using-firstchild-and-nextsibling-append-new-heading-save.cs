// Load a markdown file, traverse to the last node using FirstChild and NextSibling, append a new heading, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Sample Title\n\nThis is a sample markdown file.");
            }

            // Convert markdown to an HTML document
            Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Traverse to the last node in the body using FirstChild and NextSibling
            Aspose.Html.Dom.Node element = doc.Body.FirstChild;
            while (element != null && element.NextSibling != null)
            {
                element = element.NextSibling;
            }

            // Append a new heading element to the body
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            Aspose.Html.Dom.Text txt = doc.CreateTextNode("Added Heading");
            h1.AppendChild(txt);
            doc.Body.AppendChild(h1);

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}