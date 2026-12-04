// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute title to "Section", and save to title_li_last_child_section.html.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            // Load the source HTML file
            var document = new Aspose.Html.HTMLDocument("source.html");

            // Select all li:last-child elements
            var elements = document.QuerySelectorAll("li:last-child");

            // Set the title attribute for each selected element
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Section");
            }

            // Save the modified document
            document.Save("title_li_last_child_section.html");

            System.Console.WriteLine("Document saved successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}