// Load nav_remove_bg.html, remove inline background-color from <nav>, add internal CSS nav { background-color:#cceeff; }, save nav_remove_bg.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "nav_remove_bg.html";

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var navCollection = document.GetElementsByTagName("nav");
            for (int i = 0; i < navCollection.Length; i++)
            {
                var nav = navCollection[i] as Aspose.Html.Dom.Element;
                if (nav != null)
                {
                    nav.RemoveAttribute("style");
                }
            }

            var styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.InnerHTML = "nav { background-color:#cceeff; }";

            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                var head = headCollection[0] as Aspose.Html.Dom.Element;
                head?.AppendChild(styleElement);
            }

            document.Save(inputPath);
            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}