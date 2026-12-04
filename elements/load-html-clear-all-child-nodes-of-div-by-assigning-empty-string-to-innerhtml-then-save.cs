// Load HTML, clear all child nodes of a div by assigning empty string to its InnerHTML, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id='target'><p>Sample</p></div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var divs = document.GetElementsByTagName("div");
            if (divs.Length > 0)
            {
                var div = divs[0] as Aspose.Html.HTMLElement;
                if (div != null)
                {
                    div.InnerHTML = string.Empty;
                }
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}