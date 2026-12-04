// Extract the value of the charset meta tag and ensure it matches the file encoding.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.html";
            string encodingName = "utf-8";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"windows-1252\"><title>Test</title></head><body>Hello</body></html>";
                File.WriteAllText(sourcePath, sampleHtml, Encoding.GetEncoding("windows-1252"));
            }

            // Read the HTML content using the desired encoding
            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding(encodingName));

            // Load the HTML document from the in‑memory string
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var metaElements = document.GetElementsByTagName("meta");

                foreach (Aspose.Html.Dom.Element meta in metaElements)
                {
                    // Direct charset attribute
                    string charset = meta.GetAttribute("charset");
                    if (!string.IsNullOrEmpty(charset))
                    {
                        if (!charset.Equals(encodingName, StringComparison.OrdinalIgnoreCase))
                        {
                            meta.SetAttribute("charset", encodingName);
                        }
                        continue;
                    }

                    // Fallback to http‑equiv Content-Type meta
                    string httpEquiv = meta.GetAttribute("http-equiv");
                    if (httpEquiv != null && httpEquiv.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                    {
                        string content = meta.GetAttribute("content");
                        if (!string.IsNullOrEmpty(content))
                        {
                            int idx = content.IndexOf("charset=", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0)
                            {
                                string current = content.Substring(idx + 8).Trim();
                                int endIdx = current.IndexOf(';');
                                if (endIdx >= 0) current = current.Substring(0, endIdx);
                                if (!current.Equals(encodingName, StringComparison.OrdinalIgnoreCase))
                                {
                                    string newContent = "text/html; charset=" + encodingName;
                                    meta.SetAttribute("content", newContent);
                                }
                            }
                        }
                    }
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Processing completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}