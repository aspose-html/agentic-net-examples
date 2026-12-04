// Load HTML, read current markup via document.DocumentElement.OuterHTML and save it as a backup HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string backupPath = "backup.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Read the current markup
            string html = document.DocumentElement.OuterHTML;

            // Save the document as a backup HTML file
            document.Save(backupPath);

            System.Console.WriteLine("Backup saved to: " + backupPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}