// Save a single webpage to a local folder with default HTMLSaveOptions and verify file creation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // URL of the webpage to save
            string url = "https://example.com";

            // Load the webpage
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url);

            // Prepare default HTML save options
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();

            // Define output folder and file path
            string outputFolder = "SavedPages";
            System.IO.Directory.CreateDirectory(outputFolder);
            string outputPath = System.IO.Path.Combine(outputFolder, "example.html");

            // Save the document
            document.Save(outputPath, options);

            // Verify that the file was created
            if (System.IO.File.Exists(outputPath))
            {
                Console.WriteLine("File saved successfully: " + outputPath);
            }
            else
            {
                Console.WriteLine("Failed to save the file.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}