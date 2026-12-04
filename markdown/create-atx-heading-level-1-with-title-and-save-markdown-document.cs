// Create an ATX heading level 1 with text "Title" and save the markdown document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            var h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            var txt = document.CreateTextNode("Title");
            h1.AppendChild(txt);
            body.AppendChild(h1);

            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            document.Save(outputPath, mdOptions);

            Console.WriteLine("Markdown document saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}