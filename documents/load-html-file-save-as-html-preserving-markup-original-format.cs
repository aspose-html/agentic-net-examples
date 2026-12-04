// Load an HTML file and save it as HTML preserving markup using HTMLSaveOptions with Original format.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml, System.Text.Encoding.UTF8);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath))
            {
                document.Save(outputPath, Aspose.Html.Saving.HTMLSaveFormat.Original);
            }

            System.Console.WriteLine("HTML saved preserving original markup to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}