// Replace name attributes with id attributes on all <a> elements and save updated HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><a name=\"link1\">Link 1</a><a href=\"#\" name=\"link2\">Link 2</a></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var anchors = document.GetElementsByTagName("a");

            for (int i = 0; i < anchors.Length; i++)
            {
                var anchor = (Aspose.Html.HTMLElement)anchors[i];
                string nameAttr = anchor.GetAttribute("name");
                if (!string.IsNullOrEmpty(nameAttr))
                {
                    anchor.SetAttribute("id", nameAttr);
                    anchor.RemoveAttribute("name");
                }
            }

            document.Save(outputPath);
            System.Console.WriteLine($"Updated HTML saved to: {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}