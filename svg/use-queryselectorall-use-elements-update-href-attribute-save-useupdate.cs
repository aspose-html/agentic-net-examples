// Use QuerySelectorAll to find all <use> elements, update their href attribute, and save to useupdate.svg.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.svg";
                string outputPath = "useupdate.svg";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
  <defs>
    <symbol id='icon' viewBox='0 0 10 10'>
      <circle cx='5' cy='5' r='5' fill='red' />
    </symbol>
  </defs>
  <use href='#icon' x='0' y='0' />
</svg>";
                    System.IO.File.WriteAllText(inputPath, sampleSvg);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Collections.NodeList useElements = document.QuerySelectorAll("use");
                for (int i = 0; i < useElements.Length; i++)
                {
                    Aspose.Html.HTMLElement useElement = (Aspose.Html.HTMLElement)useElements[i];
                    string currentHref = useElement.GetAttribute("href");
                    string newHref = "updated/" + (currentHref ?? string.Empty);
                    useElement.SetAttribute("href", newHref);
                }

                document.Save(outputPath);
                System.Console.WriteLine("Updated SVG saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}