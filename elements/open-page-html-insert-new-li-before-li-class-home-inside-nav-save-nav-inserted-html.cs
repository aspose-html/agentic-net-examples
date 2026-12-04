// Open page.html, insert a new li before existing li class 'home' inside nav, and save nav_inserted.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "nav_inserted.html";

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <nav> element
            Aspose.Html.Collections.HTMLCollection navCollection = document.GetElementsByTagName("nav");
            if (navCollection.Length == 0)
                throw new Exception("No <nav> element found in the document.");

            Aspose.Html.Dom.Element navElement = (Aspose.Html.Dom.Element)navCollection[0];

            // Find the <li> with class 'home' inside the <nav>
            Aspose.Html.Collections.HTMLCollection liCollection = navElement.GetElementsByTagName("li");
            Aspose.Html.Dom.Element targetLi = null;
            for (int i = 0; i < liCollection.Length; i++)
            {
                var li = (Aspose.Html.Dom.Element)liCollection[i];
                string classAttr = li.GetAttribute("class");
                if (!string.IsNullOrEmpty(classAttr) && classAttr.Contains("home"))
                {
                    targetLi = li;
                    break;
                }
            }

            if (targetLi == null)
                throw new Exception("No <li> element with class 'home' found inside <nav>.");

            // Create a new <li> element
            Aspose.Html.Dom.Element newLi = (Aspose.Html.Dom.Element)document.CreateElement("li");
            newLi.AppendChild(document.CreateTextNode("New Item"));

            // Insert the new <li> before the target <li>
            navElement.InsertBefore(newLi, targetLi);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}