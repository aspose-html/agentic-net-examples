// Create a DIV element with CreateElement, append it to Body, and save as div_added.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;
            var div = document.CreateElement("div");
            body.AppendChild(div);
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            string outputPath = "div_added.html";
            document.Save(outputPath, options);
            System.Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}