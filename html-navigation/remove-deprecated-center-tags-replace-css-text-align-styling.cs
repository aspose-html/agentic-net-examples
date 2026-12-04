// Remove all deprecated <center> tags and replace them with CSS text‑align styling.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with <center> tags
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><center><p>Centered paragraph.</p></center><div><center>Another centered text.</center></div></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <center> elements
            Aspose.Html.Collections.HTMLCollection centers = document.GetElementsByTagName("center");

            // Iterate backwards to safely replace elements
            for (int i = centers.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Element centerElement = (Aspose.Html.Dom.Element)centers[i];

                // Create a <div> element with CSS text-align styling
                Aspose.Html.HTMLElement divElement = (Aspose.Html.HTMLElement)document.CreateElement("div");
                divElement.SetAttribute("style", "text-align:center;");

                // Move all child nodes from <center> to the new <div>
                while (centerElement.FirstChild != null)
                {
                    divElement.AppendChild(centerElement.FirstChild);
                }

                // Replace the <center> element with the new <div>
                Aspose.Html.Dom.Node parent = centerElement.ParentNode;
                if (parent != null)
                {
                    parent.ReplaceChild(divElement, centerElement);
                }
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("Processing completed. Modified file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}