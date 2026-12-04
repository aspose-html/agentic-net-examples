// Convert all uppercase heading texts to title case while preserving their hash level markers.

using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;
using Aspose.Html.Converters;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.md";
            string outputPath = "output.md";
            string htmlOutputPath = "output.html";

            // Ensure a sample markdown file exists
            if (!File.Exists(inputPath))
            {
                string sample = "# SAMPLE TITLE\n" +
                                "Some content.\n" +
                                "## ANOTHER HEADING\n" +
                                "More content.\n" +
                                "### Mixed Case Heading\n";
                File.WriteAllText(inputPath, sample, Encoding.UTF8);
            }

            // Read all lines from the markdown file
            string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                // Check if the line starts with one or more '#'
                int hashCount = 0;
                while (hashCount < line.Length && line[hashCount] == '#')
                    hashCount++;

                if (hashCount > 0)
                {
                    // Extract the heading text after the hashes
                    string remainder = line.Substring(hashCount).TrimStart();
                    if (!string.IsNullOrEmpty(remainder))
                    {
                        // Determine if the heading text is all uppercase (ignoring non-letter characters)
                        string lettersOnly = "";
                        foreach (char c in remainder)
                        {
                            if (char.IsLetter(c))
                                lettersOnly += c;
                        }

                        if (!string.IsNullOrEmpty(lettersOnly) && lettersOnly == lettersOnly.ToUpperInvariant())
                        {
                            // Convert to title case
                            string lower = remainder.ToLowerInvariant();
                            string title = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lower);
                            // Reconstruct the line preserving original hash count
                            lines[i] = new string('#', hashCount) + " " + title;
                        }
                    }
                }
            }

            // Write the modified markdown to the output file
            File.WriteAllLines(outputPath, lines, Encoding.UTF8);

            // Compute SHA-256 hash of the output file
            byte[] outputBytes = File.ReadAllBytes(outputPath);
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(outputBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));
                Console.WriteLine($"Modified markdown saved to: {outputPath}");
                Console.WriteLine($"SHA-256 hash: {sb}");
            }

            // Convert the modified markdown to HTML using Aspose.Html
            using (MemoryStream mdStream = new MemoryStream(Encoding.UTF8.GetBytes(File.ReadAllText(outputPath, Encoding.UTF8))))
            {
                // ConvertMarkdown returns an HTMLDocument
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");
                // Save the HTML document
                htmlDoc.Save(htmlOutputPath);
                Console.WriteLine($"Converted HTML saved to: {htmlOutputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}