// Render an HTML document to XPS with landscape orientation by setting XpsRenderingOptions.PageOrientation.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello, XPS!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            var options = new Aspose.Html.Rendering.Xps.XpsRenderingOptions();

            var anyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(11),
                    Aspose.Html.Drawing.Length.FromInches(8.5)),
                new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

            options.PageSetup.AnyPage = anyPage;

            string xpsPath = "output.xps";

            var device = new Aspose.Html.Rendering.Xps.XpsDevice(options, xpsPath);

            document.RenderTo(device);

            Console.WriteLine("HTML rendered to XPS successfully: " + xpsPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}