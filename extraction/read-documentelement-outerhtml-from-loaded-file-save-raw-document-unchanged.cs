// Read DocumentElement.OuterHTML from the loaded file and save it unchanged as raw_document.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose!</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                string html = document.DocumentElement.OuterHTML;
                string outputPath = "raw_document.html";
                File.WriteAllText(outputPath, html);
                Console.WriteLine("OuterHTML saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}