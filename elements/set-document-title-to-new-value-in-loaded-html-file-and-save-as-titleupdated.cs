// Set the document title to a new value in a loaded HTML file and save as titleUpdated.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "titleUpdated.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Old Title</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            document.Title = "New Title";
            document.Save(outputPath);

            System.Console.WriteLine("Document title updated and saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}