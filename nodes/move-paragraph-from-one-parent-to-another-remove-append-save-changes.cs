// Move a paragraph from one parent to another by removing and appending, then save changes.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define output file path
            string outputPath = "output.html";

            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = document.Body;

            // Create first parent <div>
            Aspose.Html.HTMLElement parentDiv1 = (Aspose.Html.HTMLElement)document.CreateElement("div");
            parentDiv1.SetAttribute("id", "parent1");

            // Create second parent <div>
            Aspose.Html.HTMLElement parentDiv2 = (Aspose.Html.HTMLElement)document.CreateElement("div");
            parentDiv2.SetAttribute("id", "parent2");

            // Create a paragraph element with text
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            paragraph.SetAttribute("style", "color:blue;");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("This paragraph will be moved.");
            paragraph.AppendChild(textNode);

            // Append paragraph to the first parent
            parentDiv1.AppendChild(paragraph);

            // Append both parents to the body
            body.AppendChild(parentDiv1);
            body.AppendChild(parentDiv2);

            // Move the paragraph from the first parent to the second parent
            parentDiv1.RemoveChild(paragraph);
            parentDiv2.AppendChild(paragraph);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}