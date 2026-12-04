// Load footer_inline_bg.html, set <footer> inline background-color hsla(300,40%,60%,0.3), save footer_bg.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "footer_inline_bg.html";
            string outputPath = "footer_bg.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><footer>Sample Footer</footer></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <footer> element
            Aspose.Html.Collections.HTMLCollection footers = document.GetElementsByTagName("footer");
            if (footers.Length > 0)
            {
                Aspose.Html.HTMLElement footer = footers[0] as Aspose.Html.HTMLElement;
                if (footer != null)
                {
                    // Set inline background-color style
                    footer.Style.SetProperty("background-color", "hsla(300,40%,60%,0.3)");
                }
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine("Footer background color applied and saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}