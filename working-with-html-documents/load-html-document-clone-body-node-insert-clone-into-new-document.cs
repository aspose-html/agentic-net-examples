// Load an HTML document, clone its body node, and insert the clone into a new document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output paths
            string inputPath = "sample.html";
            string outputPath = "cloned.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the original HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element from the original document
            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = null;
            if (bodyCollection.Length > 0)
            {
                body = (Aspose.Html.HTMLElement)bodyCollection[0];
            }

            if (body == null)
            {
                throw new InvalidOperationException("Body element not found in the source document.");
            }

            // Clone the body node (deep clone)
            Aspose.Html.HTMLElement clonedBody = (Aspose.Html.HTMLElement)body.CloneNode(true);

            // Create a new empty HTML document from a minimal HTML string
            string blankHtml = "<html><head></head><body></body></html>";
            Aspose.Html.HTMLDocument newDocument = new Aspose.Html.HTMLDocument(blankHtml, "about:blank");

            // Get the <body> element of the new document
            Aspose.Html.Collections.HTMLCollection newBodyCollection = newDocument.GetElementsByTagName("body");
            Aspose.Html.HTMLElement newBody = null;
            if (newBodyCollection.Length > 0)
            {
                newBody = (Aspose.Html.HTMLElement)newBodyCollection[0];
            }

            if (newBody == null)
            {
                throw new InvalidOperationException("Body element not found in the new document.");
            }

            // Insert the cloned body into the new document
            newBody.AppendChild(clonedBody);

            // Save the new document
            newDocument.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}