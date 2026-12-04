// Select section > h2 headings, assign missing ids, and export id list to ids.txt.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = "InputHtml";
                string outputFolder = "OutputHtml";

                if (!System.IO.Directory.Exists(outputFolder))
                    System.IO.Directory.CreateDirectory(outputFolder);

                foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
                {
                    var document = new Aspose.Html.HTMLDocument(htmlPath);
                    var headings = document.QuerySelectorAll("h2");
                    var ids = new System.Collections.Generic.List<string>();

                    for (int i = 0; i < headings.Length; i++)
                    {
                        var element = (Aspose.Html.HTMLElement)headings[i];
                        string id = element.GetAttribute("id");
                        if (string.IsNullOrEmpty(id))
                        {
                            id = "heading-" + i;
                            element.SetAttribute("id", id);
                        }
                        ids.Add(id);
                    }

                    string fileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(htmlPath);
                    string outputHtmlPath = System.IO.Path.Combine(outputFolder, fileNameWithoutExt + ".html");
                    document.Save(outputHtmlPath);

                    string idsPath = System.IO.Path.Combine(outputFolder, fileNameWithoutExt + "_ids.txt");
                    System.IO.File.WriteAllLines(idsPath, ids);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}