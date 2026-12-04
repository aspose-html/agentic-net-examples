// Load html_hr_border_hsla.html, set <hr> inline border-style solid and border-color hsla(180,30%,40%,0.6), save html_hr_border_hsla.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "html_hr_border_hsla.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><hr></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.HTMLCollection hrs = document.GetElementsByTagName("hr");
            for (int i = 0; i < hrs.Length; i++)
            {
                var element = hrs[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BorderStyle = "solid";
                    element.Style.BorderColor = "hsla(180,30%,40%,0.6)";
                }
            }

            document.Save(inputPath);
            System.Console.WriteLine("HTML file processed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}