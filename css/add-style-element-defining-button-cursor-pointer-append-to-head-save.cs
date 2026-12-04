// Add a style element defining .button { cursor: pointer; }, append to head, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = ".button { cursor: pointer; }";

            Aspose.Html.Dom.Element head = System.Linq.Enumerable.First(document.GetElementsByTagName("head"));
            head.AppendChild(style);

            document.Save(outputPath);

            System.Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}