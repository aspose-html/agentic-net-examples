// Use QuerySelector to find the first table element and add a caption describing its purpose.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<html><body><table><tr><td>Cell</td></tr></table></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Dom.Element table = document.QuerySelector("table");
            if (table != null)
            {
                Aspose.Html.HTMLElement caption = (Aspose.Html.HTMLElement)document.CreateElement("caption");
                caption.TextContent = "This table shows sample data.";
                table.InsertBefore(caption, table.FirstChild);
            }
            document.Save("output.html");
            Console.WriteLine("Document saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}