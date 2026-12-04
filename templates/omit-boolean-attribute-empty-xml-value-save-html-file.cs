// Omit a boolean attribute by providing empty XML value and save the resulting HTML file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlTemplate = "<!DOCTYPE html><html><body><input type=\"checkbox\" checked=\"checked\"/></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");
            var input = (Aspose.Html.HTMLInputElement)document.GetElementsByTagName("input")[0];
            input.SetAttribute("checked", "");
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}