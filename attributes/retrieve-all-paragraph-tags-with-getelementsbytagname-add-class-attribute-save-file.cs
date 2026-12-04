// Retrieve all paragraph tags with GetElementsByTagName, add a class attribute, and save the file.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>First</p><p>Second</p></body></html>";
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("p");

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                element.SetAttribute("class", "myClass");
            }

            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}