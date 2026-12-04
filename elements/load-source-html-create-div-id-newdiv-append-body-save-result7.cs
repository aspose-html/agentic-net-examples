// Load source.html, create a new 'div' element with id 'newDiv', append to body, and save as result7.html.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result7.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            Aspose.Html.HTMLElement newDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            newDiv.SetAttribute("id", "newDiv");

            body.AppendChild(newDiv);

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}