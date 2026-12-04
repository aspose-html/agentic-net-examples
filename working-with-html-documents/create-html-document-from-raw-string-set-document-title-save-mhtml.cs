// Create an HTML document from a raw string, set document title, and save as MHTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title></title></head><body><p>Hello, Aspose.HTML!</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            document.Title = "My Document Title";

            string outputPath = "output.mhtml";
            document.Save(outputPath, Aspose.Html.Saving.HTMLSaveFormat.MHTML);

            System.Console.WriteLine("MHTML file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}