// Set a static attribute value in the HTML template and save the resulting HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string templatePath = "template.html";
            string outputPath = "output.html";

            // Create a minimal template file if it does not exist
            if (!System.IO.File.Exists(templatePath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myDiv\"></div></body></html>";
                System.IO.File.WriteAllText(templatePath, htmlContent);
            }

            // Load the HTML template
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(templatePath))
            {
                // Get the first <div> element and set a static attribute
                Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)document.GetElementsByTagName("div")[0];
                div.SetAttribute("data-value", "123");

                // Save the modified HTML
                document.Save(outputPath);
            }

            System.Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}