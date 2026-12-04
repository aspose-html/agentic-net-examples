// Load HTML, create a form with action attribute, add an input with type attribute, append to body, save.

using System;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><head></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var body = (Aspose.Html.HTMLElement)Enumerable.First(document.GetElementsByTagName("body"));

            var form = (Aspose.Html.HTMLElement)document.CreateElement("form");
            form.SetAttribute("action", "https://example.com/submit");

            var input = (Aspose.Html.HTMLElement)document.CreateElement("input");
            input.SetAttribute("type", "text");

            form.AppendChild(input);
            body.AppendChild(form);

            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save("output.html", options);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}