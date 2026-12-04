// Load an HTML file from disk into a DOM object using default parsing options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>"
                );
            }

            // Load the HTML file into a DOM object using default parsing options
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Example usage: output the document title
            Console.WriteLine("HTML document loaded. Title: " + document.Title);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}