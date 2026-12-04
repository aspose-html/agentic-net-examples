// Create a reusable method that adds missing alt attributes to images across multiple HTML files.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a folder for sample HTML files
            string folder = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "SampleHtml");
            System.IO.Directory.CreateDirectory(folder);

            // Sample HTML file paths
            string[] inputFiles = new string[]
            {
                System.IO.Path.Combine(folder, "sample1.html"),
                System.IO.Path.Combine(folder, "sample2.html")
            };

            // Create minimal sample HTML content
            System.IO.File.WriteAllText(inputFiles[0],
                "<html><body><img src='img1.png'></body></html>");
            System.IO.File.WriteAllText(inputFiles[1],
                "<html><body><img src='img2.png' alt='Existing alt'></body></html>");

            // Process each file and save the result
            foreach (string inputPath in inputFiles)
            {
                string outputPath = System.IO.Path.Combine(
                    folder,
                    System.IO.Path.GetFileNameWithoutExtension(inputPath) + "_updated.html");

                AddMissingAltAttributes(inputPath, outputPath);
                System.Console.WriteLine($"Processed: {inputPath} -> {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void AddMissingAltAttributes(string inputPath, string outputPath)
    {
        // Load the HTML document from file
        var document = new Aspose.Html.HTMLDocument(inputPath);

        // Retrieve all <img> elements
        Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

        // Iterate and add missing alt attributes
        foreach (Aspose.Html.Dom.Element node in images)
        {
            var img = node as Aspose.Html.HTMLImageElement;
            if (img != null)
            {
                string alt = img.GetAttribute("alt");
                if (string.IsNullOrWhiteSpace(alt))
                {
                    string autoAlt = "Image";
                    img.SetAttribute("alt", autoAlt);
                }
            }
        }

        // Save the modified document
        document.Save(outputPath);
    }
}