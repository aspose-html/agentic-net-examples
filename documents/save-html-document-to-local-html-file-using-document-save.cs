// Save an HTMLDocument to a local .html file using document.Save(path).

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                Aspose.Html.Dom.Text text = document.CreateTextNode("Hello, Aspose!");
                document.Body.AppendChild(text);
                document.Save(outputPath);
            }
            Console.WriteLine($"HTML document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}