// Load an HTML document, clone its body, and insert the clone into a new document's body.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the source HTML document
            Aspose.Html.HTMLDocument sourceDoc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element from the source document
            Aspose.Html.HTMLElement sourceBody = (Aspose.Html.HTMLElement)sourceDoc.GetElementsByTagName("body")[0];

            // Clone the body (deep clone)
            Aspose.Html.HTMLElement clonedBody = (Aspose.Html.HTMLElement)sourceBody.CloneNode(true);

            // Create a new empty HTML document
            Aspose.Html.HTMLDocument newDoc = new Aspose.Html.HTMLDocument();

            // Get the <body> element of the new document
            Aspose.Html.HTMLElement newBody = (Aspose.Html.HTMLElement)newDoc.GetElementsByTagName("body")[0];

            // Insert the cloned body into the new document's body
            newBody.AppendChild(clonedBody);

            // Save the new document
            newDoc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}