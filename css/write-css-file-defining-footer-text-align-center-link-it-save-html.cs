// Write CSS file defining .footer { text-align: center; }, link it, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string cssPath = "footer.css";
            string cssContent = ".footer { text-align: center; }";
            File.WriteAllText(cssPath, cssContent);

            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"footer.css\" /></head><body><div class=\"footer\">Footer text</div></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}