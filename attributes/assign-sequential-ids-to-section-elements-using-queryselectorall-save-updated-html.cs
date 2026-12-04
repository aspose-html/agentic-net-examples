// Assign sequential ids to all <section> elements using QuerySelectorAll and save updated HTML.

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><section>First</section><section>Second</section><section>Third</section></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all <section> elements
            var nodeList = document.QuerySelectorAll("section");

            // Assign sequential ids
            for (int i = 0; i < nodeList.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)nodeList[i];
                element.SetAttribute("id", "section" + (i + 1));
            }

            // Save the updated HTML
            document.Save(outputPath);
            Console.WriteLine("Updated HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}