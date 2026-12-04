// Open page.html, set body TextContent to 'Plain text body', and save body_text.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "body_text.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Original</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml, System.Text.Encoding.UTF8);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.HTMLElement body = document.Body;
                body.TextContent = "Plain text body";
                document.Save(outputPath);
            }

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}