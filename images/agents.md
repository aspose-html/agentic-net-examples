---
name: images
description: C# examples for Images using Aspose.HTML for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS - Images

## Persona

You are a C# developer specializing in HTML document conversion and DOM manipulation using Aspose.HTML for .NET,
working within the **Images** category.
This folder contains standalone C# examples for Images operations.
See the root [AGENTS.md](../AGENTS.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.Html;`
- `using Aspose.Html.Dom;`
- `using Aspose.Html.Converters;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [add-caption-divs-before-each-image-in-images-collection-save-as-images-captioned.cs](./add-caption-divs-before-each-image-in-images-collection-save-as-images-captioned.cs) | `ImageSaveOptions` | Add caption DIVs before each image in Images collection and save as images_captioned.html. |
| [add-div-with-image-and-alt-text-to-page-save-as-image-div.cs](./add-div-with-image-and-alt-text-to-page-save-as-image-div.cs) | `ImageSaveOptions` | Open page.html, add a div containing an image with alt text, and save image_div.html. |
| [add-title-attribute-to-img-in-local-html-for-accessibility-and-save-updated-html.cs](./add-title-attribute-to-img-in-local-html-for-accessibility-and-save-updated-html.cs) | `Accessibility` | In supplied local HTML, use SetAttribute to add a title attribute to an <img> element for ... |
| [add-webp-image-with-alt-and-inline-max-width-to-local-html.cs](./add-webp-image-with-alt-and-inline-max-width-to-local-html.cs) | `ImageSaveOptions` | In supplied local HTML, add a WebP image using an <img> tag, set alt text, and apply inlin... |
| [append-benign-local-image-insertion-script-to-local-html-createelement-appendchild-save-updated-html.cs](./append-benign-local-image-insertion-script-to-local-html-createelement-appendchild-save-updated-html.cs) | `ImageSaveOptions` | In supplied local HTML, append a supplied benign local image-insertion script to the docum... |
| [append-existing-img-to-body-in-supplied-local-html-save-updated-html.cs](./append-existing-img-to-body-in-supplied-local-html-save-updated-html.cs) |  | In supplied local HTML, append the existing img element to the body using AppendChild and ... |
| [append-supplied-img-base64-to-local-html-body-after-first-paragraph-save-updated-html.cs](./append-supplied-img-base64-to-local-html-body-after-first-paragraph-save-updated-html.cs) |  | In supplied local HTML, append an img with supplied Base64 content element to the body aft... |
| [apply-responsive-css-class-to-img-using-setattribute-and-save-updated-html.cs](./apply-responsive-css-class-to-img-using-setattribute-and-save-updated-html.cs) |  | In supplied local HTML, apply the responsive CSS class to the <img> element using SetAttri... |
| [create-treewalker-custom-onlyimagefilter-traverse-images-set-width-200-save.cs](./create-treewalker-custom-onlyimagefilter-traverse-images-set-width-200-save.cs) | `NodeIterator` | Create a TreeWalker with custom OnlyImageFilter, traverse images, set width attribute to 2... |
| [create-treewalker-with-custom-image-filter-iterate-images-add-loading-lazy-attribute-save.cs](./create-treewalker-with-custom-image-filter-iterate-images-add-loading-lazy-attribute-save.cs) | `NodeIterator` | Create a TreeWalker with custom OnlyImageFilter, iterate images, add loading='lazy' attrib... |
| [create-treewalker-with-custom-onlyimagefilter-locate-first-image-change-src-attribute-save.cs](./create-treewalker-with-custom-onlyimagefilter-locate-first-image-change-src-attribute-save.cs) | `NodeIterator`, `ImageSaveOptions` | Create a TreeWalker with custom OnlyImageFilter, locate the first image, change its src at... |
| [embed-small-graphic-in-supplied-local-html-by-setting-img-src-to-base64-data-uri-and-save-updated-html.cs](./embed-small-graphic-in-supplied-local-html-by-setting-img-src-to-base64-data-uri-and-save-updated-html.cs) | `Url` | In supplied local HTML, embed a small graphic by setting the src attribute of an <img> ele... |
| [generate-html-image-gallery-using-data-index-values-insert-before-footer-save-html.cs](./generate-html-image-gallery-using-data-index-values-insert-before-footer-save-html.cs) | `ImageSaveOptions` | Generate an HTML image gallery using data-index values and insert before footer, then save... |
| [implement-custom-onlyimagefilter-inheriting-nodefilter-create-treewalker-add-missing-alt-attributes-save.cs](./implement-custom-onlyimagefilter-inheriting-nodefilter-create-treewalker-add-missing-alt-attributes-save.cs) | `NodeIterator` | Implement custom OnlyImageFilter inheriting NodeFilter, create a TreeWalker, add missing a... |
| [insert-gif-decorative-background-into-div-using-css-background-image-in-local-html-save-updated-html.cs](./insert-gif-decorative-background-into-div-using-css-background-image-in-local-html-save-updated-html.cs) | `ImageSaveOptions` | In supplied local HTML, insert a GIF image as a decorative background on a <div> using a C... |
| [insert-img-200px-square-into-local-html-save-updated.cs](./insert-img-200px-square-into-local-html-save-updated.cs) | `ImageSaveOptions` | In supplied local HTML, insert an <img> element with width and height attributes both set ... |
| [insert-javascript-block-creates-img-element-sets-attributes-appends-to-footer-save-updated-html.cs](./insert-javascript-block-creates-img-element-sets-attributes-appends-to-footer-save-updated-html.cs) |  | In supplied local HTML, insert a JavaScript block that creates an <img> element, sets attr... |
| [load-html-apply-supplied-per-image-alt-text-create-mapping-text-file.cs](./load-html-apply-supplied-per-image-alt-text-create-mapping-text-file.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text, then create a text file mapping imag... |
| [load-html-apply-supplied-per-image-alt-text-generate-filename-list.cs](./load-html-apply-supplied-per-image-alt-text-generate-filename-list.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then generate a text file ... |
| [load-html-apply-supplied-per-image-alt-text-generate-text-file-of-filenames-and-alt.cs](./load-html-apply-supplied-per-image-alt-text-generate-text-file-of-filenames-and-alt.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then generate a text file ... |
| [load-html-apply-supplied-per-image-alt-text-missing-images-save-accessible.cs](./load-html-apply-supplied-per-image-alt-text-missing-images-save-accessible.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to missing images, and save the docum... |
| [load-html-apply-supplied-per-image-alt-text-produce-summary-text-file.cs](./load-html-apply-supplied-per-image-alt-text-produce-summary-text-file.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then produce a text file s... |
| [load-html-apply-supplied-per-image-alt-text-save-counting-images-alt.cs](./load-html-apply-supplied-per-image-alt-text-save-counting-images-alt.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then save a text file coun... |
| [load-html-apply-supplied-per-image-alt-text-to-images-create-summary-text-file.cs](./load-html-apply-supplied-per-image-alt-text-to-images-create-summary-text-file.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then create a text file su... |
| [load-html-create-image-element-set-src-attribute-local-path-append-body-save.cs](./load-html-create-image-element-set-src-attribute-local-path-append-body-save.cs) | `ImageSaveOptions`, `HTMLDocument` | Load HTML, create an image element, set src attribute to a local path, append to body, sav... |
| [load-html-file-apply-supplied-per-image-alt-text-compute-percentage-of-images-with-alt-attributes-save.cs](./load-html-file-apply-supplied-per-image-alt-text-compute-percentage-of-images-with-alt-attributes-save.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text, then compute percentage of images wi... |
| [load-html-file-apply-supplied-per-image-alt-text-create-text-file-listing-image-indices-with-alt-values.cs](./load-html-file-apply-supplied-per-image-alt-text-create-text-file-listing-image-indices-with-alt-values.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text, then create a text file listing imag... |
| [load-html-file-apply-supplied-per-image-alt-text-list-originally-alt-less-images-text-file.cs](./load-html-file-apply-supplied-per-image-alt-text-list-originally-alt-less-images-text-file.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text, then list all originally alt-less im... |
| [load-html-file-apply-supplied-per-image-alt-text-save-document-to-output-directory.cs](./load-html-file-apply-supplied-per-image-alt-text-save-document-to-output-directory.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then save the document to ... |
| [load-html-file-apply-supplied-per-image-alt-text-save-filenames-with-generated-alt.cs](./load-html-file-apply-supplied-per-image-alt-text-save-filenames-with-generated-alt.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then save a list of filena... |
| [load-html-file-apply-supplied-per-image-alt-text-save-updated-document.cs](./load-html-file-apply-supplied-per-image-alt-text-save-updated-document.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then save the document wit... |
| [load-html-file-apply-supplied-per-image-alt-text-to-images-list-image-elements-with-alt-and-save.cs](./load-html-file-apply-supplied-per-image-alt-text-to-images-list-image-elements-with-alt-and-save.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then list each image eleme... |
| [load-html-file-apply-supplied-per-image-alt-text-to-images-save-csv-filenames-alt-values.cs](./load-html-file-apply-supplied-per-image-alt-text-to-images-save-csv-filenames-alt-values.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, apply supplied per-image alt text to images, then save a CSV of filenam... |
| [load-html-file-count-images-missing-alt-text-write-counts-to-text-file.cs](./load-html-file-count-images-missing-alt-text-write-counts-to-text-file.cs) | `HTMLDocument` | Load an HTML file, count images and missing alt text, and write the counts to a text file. |
| [load-html-file-create-report-of-each-image-element-with-alt-attribute-and-save.cs](./load-html-file-create-report-of-each-image-element-with-alt-attribute-and-save.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, create a report of each image element with its alt attribute, and save ... |
| [load-html-file-derive-missing-fallback-alt-labels-from-image-filenames-save-updated-html.cs](./load-html-file-derive-missing-fallback-alt-labels-from-image-filenames-save-updated-html.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, derive missing fallback alt labels from image filenames, and save the u... |
| [load-html-file-find-images-alt-only-whitespace-clear-alt-attribute-save.cs](./load-html-file-find-images-alt-only-whitespace-clear-alt-attribute-save.cs) | `HTMLDocument` | Load an HTML file, find images whose alt contains only whitespace, clear the alt attribute... |
| [load-html-file-generate-alt-text-from-image-filenames-without-extensions-for-missing-alt-and-save.cs](./load-html-file-generate-alt-text-from-image-filenames-without-extensions-for-missing-alt-and-save.cs) | `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, generate alt text from image filenames without extensions for missing a... |
| [load-html-file-generate-lowercase-filename-alt-text-for-images-lacking-alt-and-save-modified-file.cs](./load-html-file-generate-lowercase-filename-alt-text-for-images-lacking-alt-and-save-modified-file.cs) | `HTMLDocument` | Load an HTML file, generate lower-case filename alt text for images lacking alt, and save ... |
| [load-html-file-prefix-filename-derived-fallback-alt-labels-auto-for-missing-alt-images-save.cs](./load-html-file-prefix-filename-derived-fallback-alt-labels-auto-for-missing-alt-images-save.cs) | `HTMLDocument` | Load an HTML file, prefix filename-derived fallback alt labels text with "auto-" for image... |
| [load-html-file-preserve-existing-meaningful-alt-text-add-filename-derived-fallback-alt-labels-to-missing-images-save.cs](./load-html-file-preserve-existing-meaningful-alt-text-add-filename-derived-fallback-alt-labels-to-missing-images-save.cs) | `HTMLDocument` | Load an HTML file, preserve existing meaningful alt text while adding filename-derived fal... |
| [load-html-file-scan-list-images-without-alt-attributes-save-list-text-file.cs](./load-html-file-scan-list-images-without-alt-attributes-save-list-text-file.cs) | `HTMLDocument` | Load an HTML file, scan to list images without alt attributes, and save list in a text fil... |
| [load-html-file-trim-leading-trailing-whitespace-from-all-existing-alt-attributes-save.cs](./load-html-file-trim-leading-trailing-whitespace-from-all-existing-alt-attributes-save.cs) | `HTMLDocument` | Load an HTML file, trim leading and trailing whitespace from all existing alt attributes, ... |
| [load-page-set-logo-alt-save.cs](./load-page-set-logo-alt-save.cs) | `ImageSaveOptions`, `HTMLDocument` | Load page.html, set alt='Company Logo' on logo image, and save logo_alt.html. |
| [load-page-update-logo-src-to-newlogo-save-logo-updated.cs](./load-page-update-logo-src-to-newlogo-save-logo-updated.cs) | `ImageSaveOptions`, `HTMLDocument` | Load page.html, update src attribute of logo image to 'newlogo.png', and save logo_updated... |
| [load-source-update-first-img-alt-to-sample-image-save-result21.cs](./load-source-update-first-img-alt-to-sample-image-save-result21.cs) | `ImageSaveOptions`, `HTMLDocument` | Load source.html, update 'alt' attribute of first 'img' element to 'Sample image', and sav... |
| [open-article-html-set-alt-attribute-image-description-on-all-img-elements-and-save-alt-updated-html.cs](./open-article-html-set-alt-attribute-image-description-on-all-img-elements-and-save-alt-updated-html.cs) | `ImageSaveOptions` | Open article.html, set alt attribute 'Image description' on all img elements, and save alt... |
| [open-gallery-add-img-photo-jpg-width-200-to-gallery-div-save-updated.cs](./open-gallery-add-img-photo-jpg-width-200-to-gallery-div-save-updated.cs) | `ImageSaveOptions` | Open gallery.html, add an img with src 'photo.jpg' and width '200' to div id 'gallery', an... |
| [open-templatehtml-create-an-img-with-src-logopng-and-alt-logo-append-to-header-and-save-finalhtml.cs](./open-templatehtml-create-an-img-with-src-logopng-and-alt-logo-append-to-header-and-save-finalhtml.cs) | `ImageSaveOptions` | Open template.html, create an img with src 'logo.png' and alt 'Logo', append to header, an... |
| [page-set-loading-lazy-on-all-img-elements.cs](./page-set-loading-lazy-on-all-img-elements.cs) | `HTMLDocument` | Open page.html, set loading='lazy' on all img elements, and save images_lazy.html. |
| [select-all-img-elements-queryselectorall-set-width-attribute-300-save-file.cs](./select-all-img-elements-queryselectorall-set-width-attribute-300-save-file.cs) |  | Select all img elements with QuerySelectorAll, set width attribute to 300, and save the fi... |
| [set-img-src-to-local-jpeg-in-supplied-html-and-save-updated-html.cs](./set-img-src-to-local-jpeg-in-supplied-html-and-save-updated-html.cs) | `ImageSaveOptions` | In supplied local HTML, set the src attribute of the <img> element to a local JPEG file us... |
| [set-src-attribute-of-img-element-to-relative-path-and-save-imagepathchanged.cs](./set-src-attribute-of-img-element-to-relative-path-and-save-imagepathchanged.cs) |  | Set the src attribute of an img element to a relative path and save as imagePathChanged.ht... |
| [supplied-local-html-assign-alt-width-height-attributes-to-img-element-using-setattribute-calls-save-updated-html.cs](./supplied-local-html-assign-alt-width-height-attributes-to-img-element-using-setattribute-calls-save-updated-html.cs) |  | In supplied local HTML, assign alt, width, and height attributes to the <img> element with... |
| [supplied-local-html-create-img-element-with-document-createelement-store-in-variable-save-updated-html.cs](./supplied-local-html-create-img-element-with-document-createelement-store-in-variable-save-updated-html.cs) |  | In supplied local HTML, create an <img> element with document.CreateElement("img") and sto... |
| [use-nodeiterator-traverse-elements-set-aria-label-attribute-descriptive-text-save.cs](./use-nodeiterator-traverse-elements-set-aria-label-attribute-descriptive-text-save.cs) | `NodeIterator`, `Accessibility` | Use NodeIterator to traverse elements, set aria-label attribute to descriptive text, and s... |
| [use-xpath-find-images-lacking-alt-attribute-assign-default-alt-text-save-changes.cs](./use-xpath-find-images-lacking-alt-attribute-assign-default-alt-text-save-changes.cs) | `XPathResult` | Use XPath to find images lacking alt attribute, assign default alt text, and save changes. |

## Category Statistics
- Total examples: 57
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Converter`
- `HTMLDocument`
- `HTMLSaveOptions`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 57
<!-- AUTOGENERATED:END -->
