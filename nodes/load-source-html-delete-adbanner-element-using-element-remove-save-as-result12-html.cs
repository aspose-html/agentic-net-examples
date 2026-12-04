// Load source.html, delete element with ID 'adBanner' using Element.Remove, and save as result12.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result12.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><div id='adBanner'>Ad</div><p>Content</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.Element element = document.GetElementById("adBanner");
            if (element != null)
            {
                element.Remove();
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}