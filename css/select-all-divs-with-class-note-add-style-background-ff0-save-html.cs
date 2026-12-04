// Select all divs with class 'note', add style attribute 'background:#ff0', and save the HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"<html><body><div class='note'>Note 1</div><div>Other</div><div class='note'>Note 2</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.NodeList notes = document.QuerySelectorAll("div.note");
            foreach (Aspose.Html.HTMLElement note in notes)
            {
                note.SetAttribute("style", "background:#ff0");
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}