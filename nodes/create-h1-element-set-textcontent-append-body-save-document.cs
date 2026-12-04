// Create an h1 element, set its TextContent, append to Body, and save the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create an <h1> element
            var h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");

            // Set its text content
            h1.TextContent = "Hello Aspose HTML";

            // Append the <h1> to the body
            body.AppendChild(h1);

            // Save the document to a file
            document.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}