// Load photo.html using HTMLDocument, set format to JPEG, set BackgroundColor to Gold, enable UseAntialiasing, convert and write gold_aa.jpg.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlPath = "photo.html";
            string outputPath = "gold_aa.jpg";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Sample Photo</h1></body></html>");
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.Gold;
            options.UseAntialiasing = true;

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}