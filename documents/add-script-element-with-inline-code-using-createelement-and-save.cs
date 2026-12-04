// Add a script element with inline code using CreateElement and save as script.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;
            var script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.TextContent = "alert('Hello, world!');";
            body.AppendChild(script);
            document.Save("script.html");
            Console.WriteLine("script.html created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}