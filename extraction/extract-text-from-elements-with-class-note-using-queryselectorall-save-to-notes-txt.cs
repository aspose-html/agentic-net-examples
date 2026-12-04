// Extract text from elements with class "note" using document.QuerySelectorAll('.note') and save to notes.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div class='note'>First note</div><p class='note'>Second note</p></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".note");
                var lines = new System.Collections.Generic.List<string>();
                foreach (Aspose.Html.HTMLElement element in elements)
                {
                    lines.Add(element.InnerHTML);
                }
                System.IO.File.WriteAllLines("notes.txt", lines);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}