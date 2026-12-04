// Load layout.html, apply inline text color hsla(120,60%,70%,0.5) to <li>, save layout_modified.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Load the HTML file
            var document = new Aspose.Html.HTMLDocument("layout.html");

            // Get all <li> elements
            var listItems = document.GetElementsByTagName("li");

            // Apply inline text color to each <li>
            for (int i = 0; i < listItems.Length; i++)
            {
                var li = listItems[i] as Aspose.Html.HTMLElement;
                if (li != null)
                {
                    li.Style.Color = "hsla(120,60%,70%,0.5)";
                }
            }

            // Save the modified document
            document.Save("layout_modified.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}