// Open page.html, set body TextContent to 'Plain text only', and save text_only.html.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "page.html";
                string outputPath = "text_only.html";

                if (!System.IO.File.Exists(sourcePath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Original content</body></html>";
                    System.IO.File.WriteAllText(sourcePath, sampleHtml);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
                Aspose.Html.HTMLElement body = document.Body;
                body.TextContent = "Plain text only";
                document.Save(outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}