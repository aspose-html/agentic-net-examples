// Change an element's TextContent to uppercase and save the resulting HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p id='mypara'>Hello World</p></body></html>";
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Dom.Element element = document.GetElementById("mypara");
                if (element != null)
                {
                    element.TextContent = element.TextContent.ToUpperInvariant();
                }

                string outputPath = "output.html";
                document.Save(outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}