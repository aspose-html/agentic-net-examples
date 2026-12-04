// Create a div element with a class attribute, append to Body, and save the modified HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Test</title></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var body = document.QuerySelector("body") as Aspose.Html.HTMLElement;
            if (body != null)
            {
                var div = document.CreateElement("div") as Aspose.Html.HTMLElement;
                if (div != null)
                {
                    div.SetAttribute("class", "myClass");
                    body.AppendChild(div);
                }
            }
            document.Save("output.html");
            Console.WriteLine("HTML saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}