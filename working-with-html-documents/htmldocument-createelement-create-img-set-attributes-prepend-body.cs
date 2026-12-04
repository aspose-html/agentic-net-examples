// Use HTMLDocument.CreateElement to create an img element, set attributes, and prepend to the body.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Ensure the document has a <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];

            // Create an <img> element and set its attributes
            Aspose.Html.Dom.Element img = document.CreateElement("img");
            img.SetAttribute("src", "https://example.com/image.png");
            img.SetAttribute("alt", "Example Image");
            img.SetAttribute("width", "200");
            img.SetAttribute("height", "150");

            // Prepend the image to the body
            if (body.FirstChild != null)
            {
                body.InsertBefore(img, body.FirstChild);
            }
            else
            {
                body.AppendChild(img);
            }

            // Save the modified document to a file
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save("output.html", options);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}