// Validate that no heading exceeds six hash characters, ensuring compliance with Markdown specifications.

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string markdownPath = "sample.md";
            string htmlPath = "output.html";

            // Create a sample markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                string[] sampleLines = new string[]
                {
                    "# Heading 1",
                    "## Heading 2",
                    "### Heading 3",
                    "#### Heading 4",
                    "##### Heading 5",
                    "###### Heading 6",
                    "####### Invalid Heading 7",
                    "Regular paragraph text."
                };
                File.WriteAllLines(markdownPath, sampleLines);
            }

            // Validate heading levels
            string[] lines = File.ReadAllLines(markdownPath);
            bool isValid = true;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                int hashCount = 0;
                while (hashCount < line.Length && line[hashCount] == '#')
                {
                    hashCount++;
                }

                if (hashCount > 0)
                {
                    // Ensure the hashes are followed by a space or end of line (Markdown heading syntax)
                    if (hashCount == line.Length || char.IsWhiteSpace(line[hashCount]))
                    {
                        if (hashCount > 6)
                        {
                            Console.WriteLine($"Invalid heading level at line {i + 1}: {hashCount} '#' characters.");
                            isValid = false;
                        }
                    }
                }
            }

            if (!isValid)
            {
                Console.WriteLine("Markdown validation failed due to heading level errors.");
                return;
            }

            // Convert Markdown to HTML using Aspose.HTML
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);
            htmlDoc.Save(htmlPath);

            // Compute SHA-256 hash of the output HTML file
            byte[] fileBytes = File.ReadAllBytes(htmlPath);
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(fileBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                string hashString = sb.ToString();
                Console.WriteLine($"Output HTML path: {Path.GetFullPath(htmlPath)}");
                Console.WriteLine($"SHA-256 hash: {hashString}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}