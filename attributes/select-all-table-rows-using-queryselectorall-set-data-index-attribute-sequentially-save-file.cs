// Select all table rows using QuerySelectorAll, set data-index attribute sequentially, and save the file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body><table><tr><td>Row1</td></tr><tr><td>Row2</td></tr></table></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Collections.NodeList rows = document.QuerySelectorAll("tr");
            for (int i = 0; i < rows.Length; i++)
            {
                var element = rows[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("data-index", i.ToString());
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("File saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}