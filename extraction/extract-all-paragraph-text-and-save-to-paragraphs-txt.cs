// Extract all paragraph text using document.QuerySelectorAll('p') and save to paragraphs.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var nodeList = document.QuerySelectorAll("p");
            var sb = new System.Text.StringBuilder();

            for (int i = 0; i < nodeList.Length; i++)
            {
                var node = nodeList[i];
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    sb.AppendLine(element.TextContent);
                }
            }

            string outputPath = "paragraphs.txt";
            System.IO.File.WriteAllText(outputPath, sb.ToString());
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}