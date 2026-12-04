// Select the first paragraph using QuerySelector, wrap its content in a blockquote, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var paragraph = document.QuerySelector("p");
            if (paragraph != null)
            {
                var blockquote = (Aspose.Html.HTMLElement)document.CreateElement("blockquote");
                while (paragraph.FirstChild != null)
                {
                    var child = paragraph.FirstChild;
                    paragraph.RemoveChild(child);
                    blockquote.AppendChild(child);
                }
                paragraph.AppendChild(blockquote);
            }
            document.Save("output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}