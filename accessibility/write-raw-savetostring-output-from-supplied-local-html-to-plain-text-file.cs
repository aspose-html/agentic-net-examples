// For supplied local HTML, write raw SaveToString output directly to a plain Text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "output.txt";

            // Ensure the input file exists; create a minimal sample if not.
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><body><p>Hello, Aspose.HTML!</p></body></html>");
            }

            string htmlContent = File.ReadAllText(sourcePath, System.Text.Encoding.UTF8);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Save the processed HTML to a temporary file and read it back as a string.
            string tempPath = Path.GetTempFileName();
            document.Save(tempPath);
            string rawHtml = File.ReadAllText(tempPath, System.Text.Encoding.UTF8);
            File.Delete(tempPath);

            // Write the raw HTML to a plain text file.
            File.WriteAllText(outputPath, rawHtml, System.Text.Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}