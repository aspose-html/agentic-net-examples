// Use QuerySelectorAll with .hidden class, set style attribute to display:none, and save the document.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                                    "<p class='hidden'>Hidden paragraph</p>" +
                                    "<div class='hidden'>Hidden div</div>" +
                                    "<p>Visible paragraph</p>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with the .hidden class
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".hidden");

            // Set style attribute to hide them
            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("style", "display:none;");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}