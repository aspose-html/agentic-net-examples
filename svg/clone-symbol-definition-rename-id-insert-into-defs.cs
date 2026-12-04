// Clone a <symbol> definition, rename its id, and insert clone into <defs>, then save to clonesymboldef.svg.

using System;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <symbol id=""originalSymbol"" viewBox=""0 0 100 100"">
      <circle cx=""50"" cy=""50"" r=""40"" fill=""red"" />
    </symbol>
  </defs>
  <use href=""#originalSymbol"" x=""0"" y=""0"" />
</svg>";
            string baseUri = "about:blank";

            using (SVGDocument doc = new SVGDocument(svgContent, baseUri))
            {
                // Locate the first <symbol> element
                HTMLCollection symbols = doc.GetElementsByTagName("symbol");
                if (symbols.Length == 0)
                    throw new Exception("No <symbol> element found in the SVG.");

                Element originalSymbol = (Element)symbols[0];

                // Clone the <symbol> and rename its id
                Element clonedSymbol = (Element)originalSymbol.CloneNode(true);
                clonedSymbol.SetAttribute("id", "clonedSymbol");

                // Locate <defs> or create it if missing
                HTMLCollection defsCollection = doc.GetElementsByTagName("defs");
                Element defsElement;
                if (defsCollection.Length > 0)
                {
                    defsElement = (Element)defsCollection[0];
                }
                else
                {
                    defsElement = doc.CreateElement("defs");
                    doc.DocumentElement.AppendChild(defsElement);
                }

                // Insert the cloned <symbol> into <defs>
                defsElement.AppendChild(clonedSymbol);

                // Save the modified SVG
                string outputPath = "clonesymboldef.svg";
                doc.Save(outputPath);
                Console.WriteLine($"SVG saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}