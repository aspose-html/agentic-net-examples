// Load sample.html, set <h2> text color to DarkCyan via inline style, save modified.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "modified.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h2>Header</h2><p>Paragraph.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find all <h2> elements and set their text color to DarkCyan
            var h2Collection = document.GetElementsByTagName("h2");
            for (int i = 0; i < h2Collection.Length; i++)
            {
                var h2 = h2Collection[i] as Aspose.Html.HTMLElement;
                if (h2 != null)
                {
                    h2.Style.Color = "DarkCyan";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}