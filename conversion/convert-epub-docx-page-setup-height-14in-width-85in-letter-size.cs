// Convert EPUB to DOCX with PageSetup height set to 14 inches and width to 8.5 inches, saving to LetterSize.docx.

public class Program
{
    public static void Main()
    {
        try
        {
            string dataDir = "Data";
            System.IO.Directory.CreateDirectory(dataDir);
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            if (!System.IO.File.Exists(inputPath))
            {
                // Create a minimal placeholder EPUB file
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }
            string outputPath = System.IO.Path.Combine(dataDir, "LetterSize.docx");

            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5),
                        Aspose.Html.Drawing.Length.FromInches(14)));
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}