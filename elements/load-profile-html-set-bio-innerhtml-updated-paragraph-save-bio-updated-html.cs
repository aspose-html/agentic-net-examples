// Load profile.html, set innerHTML of element id 'bio' to updated paragraph, and save bio_updated.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "profile.html";
            string outputPath = "bio_updated.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id=\"bio\"><p>Original bio.</p></div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'bio' and update its inner HTML
            Aspose.Html.HTMLElement bioElement = (Aspose.Html.HTMLElement)document.GetElementById("bio");
            if (bioElement != null)
            {
                bioElement.InnerHTML = "<p>Updated bio paragraph.</p>";
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}