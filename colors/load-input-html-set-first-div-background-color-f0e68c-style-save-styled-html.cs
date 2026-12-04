// Load input.html, set first div background color #F0E68C using SetAttribute style, save styled.html.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div>Sample Div</div><p>Other content</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <div> element
            Aspose.Html.Collections.HTMLCollection divs = document.GetElementsByTagName("div");
            if (divs.Length > 0)
            {
                Aspose.Html.HTMLElement firstDiv = divs[0] as Aspose.Html.HTMLElement;
                if (firstDiv != null)
                {
                    firstDiv.SetAttribute("style", "background-color:#F0E68C;");
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}