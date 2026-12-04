// Set role attribute on navigation element to 'navigation' and save the modified document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav>Menu</nav></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var navCollection = document.GetElementsByTagName("nav");
            if (navCollection.Length > 0)
            {
                var navElement = navCollection[0] as Aspose.Html.HTMLElement;
                if (navElement != null)
                {
                    navElement.SetAttribute("role", "navigation");
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine($"Modified document saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}