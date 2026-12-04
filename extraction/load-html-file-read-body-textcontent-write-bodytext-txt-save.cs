// Load an HTML file, read the body TextContent and write it to "bodytext.txt", then save the text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "bodytext.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Hello, World!</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                string bodyText = document.Body.TextContent;
                System.IO.File.WriteAllText(outputPath, bodyText);
            }

            Console.WriteLine("Body text extracted to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}