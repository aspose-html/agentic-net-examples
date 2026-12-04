// Update existing base tag href attribute to a new domain for site migration.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";
            string newDomain = "https://newdomain.com/";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection baseElements = document.GetElementsByTagName("base");
                if (baseElements.Length > 0)
                {
                    Aspose.Html.Dom.Element baseElement = (Aspose.Html.Dom.Element)baseElements[0];
                    baseElement.SetAttribute("href", newDomain);
                }
                else
                {
                    Aspose.Html.Collections.HTMLCollection headElements = document.GetElementsByTagName("head");
                    if (headElements.Length > 0)
                    {
                        Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headElements[0];
                        Aspose.Html.HTMLElement newBase = (Aspose.Html.HTMLElement)document.CreateElement("base");
                        newBase.SetAttribute("href", newDomain);
                        head.AppendChild(newBase);
                    }
                }

                document.Save(outputPath);
            }

            Console.WriteLine("Base tag href updated and document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}