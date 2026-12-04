// Wrap existing body content inside a new section element in a loaded HTML file and save as wrappedSection.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "wrappedSection.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a new <section> element
            Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)document.CreateElement("section");

            // Move all existing child nodes of body into the new section
            while (body.FirstChild != null)
            {
                Aspose.Html.Dom.Node child = body.FirstChild;
                body.RemoveChild(child);
                section.AppendChild(child);
            }

            // Append the section back to the body
            body.AppendChild(section);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}