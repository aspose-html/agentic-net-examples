---
name: svg
description: C# examples for Svg using Aspose.HTML for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS - Svg

## Persona

You are a C# developer specializing in HTML document conversion and DOM manipulation using Aspose.HTML for .NET,
working within the **Svg** category.
This folder contains standalone C# examples for Svg operations.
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
| [attach-onreadystatechange-handler-invoke-navigate-wait-readystate-complete-save-readystate.cs](./attach-onreadystatechange-handler-invoke-navigate-wait-readystate-complete-save-readystate.cs) | `SVGDocument` | Attach an OnReadyStateChange handler, invoke Navigate, wait for ReadyState complete, and s... |
| [clone-g-group-node-add-transform-attribute-insert-before-original-save-transformedg.cs](./clone-g-group-node-add-transform-attribute-insert-before-original-save-transformedg.cs) | `SVGDocument` | Clone a <g> group node, add a transform attribute, insert before original, and save to tra... |
| [clone-supplied-svg-root-change-width-replace-root-new-svgdocument-importnode-save-svg.cs](./clone-supplied-svg-root-change-width-replace-root-new-svgdocument-importnode-save-svg.cs) | `SVGDocument` | Clone a supplied SVG root, change its width, replace the root in a new SVGDocument through... |
| [clone-symbol-definition-rename-id-insert-into-defs.cs](./clone-symbol-definition-rename-id-insert-into-defs.cs) | `SVGDocument` | Clone a <symbol> definition, rename its id, and insert clone into <defs>, then save to clo... |
| [clone-symbol-element-change-id-append-to-root-save-clonesymbol.cs](./clone-symbol-element-change-id-append-to-root-save-clonesymbol.cs) | `SVGDocument` | Clone a <symbol> element with CloneNode(true), change its id, append to root, and save to ... |
| [create-circle-element-using-createelementns-set-r-attribute-append-to-root-save-svg.cs](./create-circle-element-using-createelementns-set-r-attribute-append-to-root-save-svg.cs) | `SVGDocument` | Create a <circle> element using CreateElementNS, set its r attribute, append to root, and ... |
| [create-filter-element-add-fegaussianblur-set-stddeviation-append-to-defs-save-filterblur.cs](./create-filter-element-add-fegaussianblur-set-stddeviation-append-to-defs-save-filterblur.cs) | `SVGDocument` | Create a <filter> element, add a <feGaussianBlur> child, set stdDeviation, and append to d... |
| [create-line-element-set-x1-y1-x2-y2-attributes-append-root-save-line-svg.cs](./create-line-element-set-x1-y1-x2-y2-attributes-append-root-save-line-svg.cs) | `SVGDocument` | Create a <line> element, set x1, y1, x2, y2 attributes, append to root, and save to line.s... |
| [create-lineargradient-element-define-stop-colors-createelementns-setattribute-append-to-defs-save-gradient.cs](./create-lineargradient-element-define-stop-colors-createelementns-setattribute-append-to-defs-save-gradient.cs) | `SVGDocument` | Create a <linearGradient> element, define stop colors with CreateElementNS and SetAttribut... |
| [create-mask-element-add-rectangle-child-set-maskunits-append-to-defs-save-mask-svg.cs](./create-mask-element-add-rectangle-child-set-maskunits-append-to-defs-save-mask-svg.cs) | `SVGDocument` | Create a <mask> element, add a rectangle child, set maskUnits, and append to defs, then sa... |
| [create-polygon-element-define-points-attribute-set-value-append-to-document-save-polygon-svg.cs](./create-polygon-element-define-points-attribute-set-value-append-to-document-save-polygon-svg.cs) | `SVGDocument` | Create a <polygon> element, define points attribute via CreateAttribute, set value, append... |
| [create-rect-element-set-fill-attribute-append-to-root-save-rect-svg.cs](./create-rect-element-set-fill-attribute-append-to-root-save-rect-svg.cs) | `SVGDocument` | Create a <rect> element, set fill attribute via CreateAttribute, append to root, and save ... |
| [create-several-ellipse-elements-set-cx-and-cy-attributes-append-to-root-save-to-ellipses-svg.cs](./create-several-ellipse-elements-set-cx-and-cy-attributes-append-to-root-save-to-ellipses-svg.cs) | `SVGDocument` | Create several <ellipse> elements, set cx and cy attributes, append to root, and save to e... |
| [create-svg-metadata-with-svg-namespace-metadata-element-and-namespace-qualified-dublin-core-title-save-svgdocument.cs](./create-svg-metadata-with-svg-namespace-metadata-element-and-namespace-qualified-dublin-core-title-save-svgdocument.cs) | `SVGDocument` | Create SVG metadata with an SVG-namespace metadata element and a namespace-qualified Dubli... |
| [dispose-svgdocument-inside-using-block-after-saving-to-disposed-svg.cs](./dispose-svgdocument-inside-using-block-after-saving-to-disposed-svg.cs) | `SVGDocument` | Dispose the SVGDocument inside a using block after saving to disposed.svg. |
| [execute-xpath-change-rect-fill-to-red-save-tallrects-resolve-svg-namespace.cs](./execute-xpath-change-rect-fill-to-red-save-tallrects-resolve-svg-namespace.cs) | `SVGDocument`, `XPathResult` | Execute XPath "//svg:rect[@height>100]" with Evaluate, change each rectangle's fill to red... |
| [execute-xpath-evaluate-circle-radius-greater-50-change-fill-save-bigcircles-resolve-svg-prefix.cs](./execute-xpath-evaluate-circle-radius-greater-50-change-fill-save-bigcircles-resolve-svg-prefix.cs) | `SVGDocument`, `XPathResult` | Execute XPath "//svg:circle[@r>50]" with Evaluate, change each circle's fill color, and sa... |
| [execute-xpath-evaluate-modify-visibility-attribute-save-targetvisibility-resolve-svg-prefix.cs](./execute-xpath-evaluate-modify-visibility-attribute-save-targetvisibility-resolve-svg-prefix.cs) | `SVGDocument`, `XPathResult` | Execute XPath "//svg:*[@id='target']" with Evaluate, modify visibility attribute, and save... |
| [execute-xpath-svg-path-evaluate-count-nodes-write-pathcount-resolve-svg-prefix.cs](./execute-xpath-svg-path-evaluate-count-nodes-write-pathcount-resolve-svg-prefix.cs) | `SVGDocument`, `XPathResult` | Execute XPath "//svg:path" using Evaluate, count nodes, and write count to pathcount.txt, ... |
| [read-contenttype-property-after-loading-write-mime-type.cs](./read-contenttype-property-after-loading-write-mime-type.cs) |  | Read the ContentType property after loading and write the MIME type to mimetype.txt. |
| [read-documentelement-tag-name-loaded-svgdocument-write-tagname.cs](./read-documentelement-tag-name-loaded-svgdocument-write-tagname.cs) |  | Read the DocumentElement tag name of a loaded SVGDocument and write it to tagname.txt. |
| [read-rootelement-baseuri-property-store-value-rooturi.cs](./read-rootelement-baseuri-property-store-value-rooturi.cs) |  | Read the RootElement BaseURI property and store the value in rooturi.txt. |
| [retrieve-first-path-element-change-stroke-attribute-save-pathstroke.cs](./retrieve-first-path-element-change-stroke-attribute-save-pathstroke.cs) | `SVGDocument` | Retrieve the first <path> element via GetElementsByTagName, change its stroke attribute, a... |
| [retrieve-rect-elements-increase-width-attribute-save-widenedrects.cs](./retrieve-rect-elements-increase-width-attribute-save-widenedrects.cs) | `SVGDocument` | Retrieve all <rect> elements via GetElementsByTagName, increase width attribute, and save ... |
| [rewind-supplied-svg-markup-stream-before-constructing-svgdocument-then-save-parsed-svg-locally.cs](./rewind-supplied-svg-markup-stream-before-constructing-svgdocument-then-save-parsed-svg-locally.cs) | `SVGDocument` | Rewind a supplied SVG markup stream before constructing SVGDocument, then save the parsed ... |
| [save-edited-svgdocument-default-save-method-final.cs](./save-edited-svgdocument-default-save-method-final.cs) | `SVGDocument` | Save the edited SVGDocument using default Save method to final.svg. |
| [save-local-svgdocument-as-svg-with-indented-xml-using-safe-local-xml-writer-no-indentation-property.cs](./save-local-svgdocument-as-svg-with-indented-xml-using-safe-local-xml-writer-no-indentation-property.cs) | `SVGDocument`, `HTMLSaveOptions` | Save a local SVGDocument as SVG and indent its XML through a safe local XML writer, withou... |
| [select-all-elements-with-class-shadow-using-queryselectorall-add-filter-attribute-save-to-shadowfilter.cs](./select-all-elements-with-class-shadow-using-queryselectorall-add-filter-attribute-save-to-shadowfilter.cs) | `SVGDocument` | Select all elements with class "shadow" using QuerySelectorAll, add a filter attribute, an... |
| [select-all-image-elements-using-queryselectorall-update-href-attributes-to-new-urls-save-imageupdate.cs](./select-all-image-elements-using-queryselectorall-update-href-attributes-to-new-urls-save-imageupdate.cs) | `SVGDocument`, `ImageSaveOptions` | Select all <image> elements using QuerySelectorAll, update href attributes to new URLs, an... |
| [select-all-text-nodes-using-getelementsbytagname-change-font-size-attribute-and-save-to-textsize.cs](./select-all-text-nodes-using-getelementsbytagname-change-font-size-attribute-and-save-to-textsize.cs) | `SVGDocument` | Select all <text> nodes using GetElementsByTagName, change font-size attribute, and save t... |
| [select-element-by-id-change-fill-attribute-save-idfill.cs](./select-element-by-id-change-fill-attribute-save-idfill.cs) | `SVGDocument` | Select an element by ID using QuerySelector, change its fill attribute with SetAttribute, ... |
| [select-element-with-class-border-via-queryselector-clear-stroke-attribute-save-borderremoved.cs](./select-element-with-class-border-via-queryselector-clear-stroke-attribute-save-borderremoved.cs) | `SVGDocument` | Select an element with class "border" via QuerySelector, clear its stroke attribute, and s... |
| [select-elements-with-class-highlight-queryselectorall-set-opacity-attribute-save-highlight.cs](./select-elements-with-class-highlight-queryselectorall-set-opacity-attribute-save-highlight.cs) | `SVGDocument` | Select all elements with class "highlight" using QuerySelectorAll, set opacity attribute, ... |
| [use-queryselectorall-use-elements-update-href-attribute-save-useupdate.cs](./use-queryselectorall-use-elements-update-href-attribute-save-useupdate.cs) | `SVGDocument` | Use QuerySelectorAll to find all <use> elements, update their href attribute, and save to ... |

## Category Statistics
- Total examples: 34
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Converter`
- `HTMLDocument`
- `HTMLSaveOptions`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 34
<!-- AUTOGENERATED:END -->
