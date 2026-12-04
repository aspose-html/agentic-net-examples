// Load source.html, read OuterHTML of element with ID 'navBar' and write to navbar.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "navbar.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id=\"navBar\"><ul><li>Home</li></ul></div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Dom.Element navElement = document.GetElementById("navBar");
                if (navElement != null)
                {
                    string outerHtml = navElement.OuterHTML;
                    System.IO.File.WriteAllText(outputPath, outerHtml);
                    Console.WriteLine("navBar element saved to " + outputPath);
                }
                else
                {
                    Console.WriteLine("Element with ID 'navBar' not found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}