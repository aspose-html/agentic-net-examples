// Start a TreeWalker at the MarkdownSyntaxTree root, selecting headings after the first, traverse subsequent nodes, and extract subheading texts into subheadings.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputFolder = "InputMarkdown";
            string outputFolder = "OutputSubheadings";

            // Ensure output folder exists
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a sample markdown file if none exist (for demonstration)
            if (Directory.GetFiles(inputFolder, "*.md").Length == 0)
            {
                if (!Directory.Exists(inputFolder))
                    Directory.CreateDirectory(inputFolder);
                string samplePath = Path.Combine(inputFolder, "sample.md");
                File.WriteAllText(samplePath,
@"# Main Title
Some introductory text.

## Subheading One
Content under subheading one.

### Sub-subheading (ignored)

## Subheading Two
More content.

# Another Top Heading
## Subheading After Second Top Heading
");
            }

            // Process each markdown file
            foreach (string mdPath in Directory.GetFiles(inputFolder, "*.md"))
            {
                List<string> subheadings = new List<string>();
                bool firstHeadingFound = false;

                foreach (string line in File.ReadAllLines(mdPath))
                {
                    string trimmed = line.Trim();

                    // Detect top-level heading (starts with a single '#')
                    if (!firstHeadingFound && trimmed.StartsWith("# ") && !trimmed.StartsWith("##"))
                    {
                        firstHeadingFound = true;
                        continue; // Skip the first heading itself
                    }

                    // After the first top-level heading, collect subheadings (lines starting with "## ")
                    if (firstHeadingFound && trimmed.StartsWith("## "))
                    {
                        // Remove leading "## " and trim whitespace
                        string subheadingText = trimmed.Substring(3).Trim();
                        subheadings.Add(subheadingText);
                    }
                }

                // Write subheadings to a text file
                string outputFileName = Path.GetFileNameWithoutExtension(mdPath) + "_subheadings.txt";
                string outputPath = Path.Combine(outputFolder, outputFileName);
                File.WriteAllLines(outputPath, subheadings);
                Console.WriteLine($"Extracted {subheadings.Count} subheadings from '{mdPath}' to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}