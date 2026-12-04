// Load html_locate_p_color_hsla.html, locate first <p>, set inline style color to hsla(300,40%,50%,0.7), save html_locate_p_color_hsla.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "html_locate_p_color_hsla.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p>Sample paragraph</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the first <p> element
            Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)document.GetElementsByTagName("p")[0];

            // Set the inline style color
            paragraph.Style.Color = "hsla(300,40%,50%,0.7)";

            // Save the modified document
            document.Save(inputPath);

            Console.WriteLine("Paragraph color updated and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}