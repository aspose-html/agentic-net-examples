// Load a local HTML document, select all divs with class 'container' using QuerySelectorAll, remove each, and save the number of removed divs.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div class='container'>First</div><div class='container'>Second</div><div>Other</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all div elements with class 'container'
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("div.container");

            int removedCount = 0;
            // Iterate backwards to safely remove nodes
            for (int i = nodes.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)nodes[i];
                if (element.ParentNode != null)
                {
                    element.ParentNode.RemoveChild(element);
                    removedCount++;
                }
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine($"Removed {removedCount} div(s) with class 'container'.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}