// Select an element by ID, remove it with RemoveChild, and save the cleaned document.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id=\"removeMe\">Delete this</div><p>Keep this</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            var element = document.GetElementById("removeMe");
            if (element != null && element.ParentNode != null)
            {
                element.ParentNode.RemoveChild(element);
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}