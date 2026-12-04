// Load page.html, append a ul with class 'nav-list' to nav element, and save nav_list.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "nav_list.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><nav></nav></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the <nav> element
            var nav = (Aspose.Html.Dom.Element)document.QuerySelector("nav");
            if (nav != null)
            {
                // Create <ul class="nav-list">
                var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
                ul.SetAttribute("class", "nav-list");

                // Append the <ul> to the <nav>
                nav.AppendChild(ul);
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}