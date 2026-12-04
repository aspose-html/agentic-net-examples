// Add a meta charset UTF-8 tag to an empty HTMLDocument and save as charsetUtf8.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "charsetUtf8.html";
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></meta></head><body></body></html>";
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                document.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}