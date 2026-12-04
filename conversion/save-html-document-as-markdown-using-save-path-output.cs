// Save an HTMLDocument as Markdown using Save(path, HTMLSaveFormat.Markdown) and generate output.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";
            string htmlCode = "<html><body><h1>Hello World</h1><p>This is a sample.</p></body></html>";
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlCode, "about:blank");
            doc.Save(outputPath, Aspose.Html.Saving.HTMLSaveFormat.Markdown);
            Console.WriteLine("Markdown saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}