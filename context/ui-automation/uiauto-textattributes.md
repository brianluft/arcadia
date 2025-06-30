# UI Automation Text Attributes

- 2021-07-07

Feedback

## In this article

This topic describes how Microsoft UI Automation exposes the format and
style properties (*text attributes*) of textual content, and provides a
list of supported text attributes.

UI Automation providers expose text attributes through the
[**GetAttributeValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itextrangeprovider-getattributevalue)
and
[**FindAttribute**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itextrangeprovider-findattribute)
methods of the
[TextRange](uiauto-about-text-and-textrange-patterns.md) control
pattern. Client applications use the
[**IUIAutomationTextRange::GetAttributeValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationtextrange-getattributevalue)
method to retrieve the value of a particular text attribute for a text
range. Clients can use the
[**IUIAutomationTextRange::FindAttribute**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationtextrange-findattribute)
method to search a text range for text that has a particular attribute.
If any matching text is found, the method creates a new text range that
contains the matching text.

The text attributes in the following list are supported by the
**TextRange** control pattern. The attribute names are derived from the
UI Automation text attribute identifiers. For example, the
**AnimationStyle** attribute is identified by clients as
[**UIA_AnimationStyleAttributeId**](uiauto-textattribute-ids.md)
(defined in Uiautomationclient.h) and by providers as
**Text_AnimationStyle_Attribute_GUID** (defined in
Uiautomationcoreapi.h). For more information about each supported text
attribute, see [**Text Attribute
Identifiers**](uiauto-textattribute-ids.md).

Note

Some of the attributes listed are supported starting with Windows 8. See
[**Text Attribute Identifiers**](uiauto-textattribute-ids.md) for
notes regarding version support.

 

This topic contains the following sections:

- [Annotation Attributes](#annotation-attributes)
- [Font Attributes](#font-attributes)
- [Language Attributes](#language-attributes)
- [Link Attribute](#link-attribute)
- [Page Margin Attributes](#page-margin-attributes)
- [Text Alignment Attributes](#text-alignment-attributes)
- [Text Color Attributes](#text-color-attributes)
- [Text Decoration Attributes](#text-decoration-attributes)
- [Text Style Attributes](#text-style-attributes)
- [Interaction and Selection
  Attributes](#interaction-and-selection-attributes)
- [Related topics](#related-topics)

## Annotation Attributes

Annotation objects and annotation types are available through the
following attributes.

| Attribute | Identifier |
|----|----|
| **AnnotationObjects** | [**UIA_AnnotationObjectsAttributeId**](uiauto-annotation-type-identifiers.md) |
| **AnnotationTypes** | [**UIA_AnnotationTypesAttributeId**](uiauto-annotation-type-identifiers.md) |

 

## Font Attributes

The name, size, and weight of a font is available through the following
attributes.

| Attribute | Identifier |
|----|----|
| **FontName** | [**UIA_FontNameAttributeId**](uiauto-textattribute-ids.md) |
| **FontSize** | [**UIA_FontSizeAttributeId**](uiauto-textattribute-ids.md) |
| **FontWeight** | [**UIA_FontWeightAttributeId**](uiauto-textattribute-ids.md) |

 

## Language Attributes

Information about the language of the text is available through the
following attributes.

| Attribute | Identifier |
|----|----|
| **Culture** | [**UIA_CultureAttributeId**](uiauto-textattribute-ids.md) |
| **TextFlowDirections** | [**UIA_TextFlowDirectionsAttributeId**](uiauto-textattribute-ids.md) |

 

## Link Attribute

The following attribute provides the text range that is the target of a
link in a document.

| Attribute | Identifier                                               |
|-----------|----------------------------------------------------------|
| **Link**  | [**UIA_LinkAttributeId**](uiauto-textattribute-ids.md) |

 

## Page Margin Attributes

The bounding rectangles of a text range do not expose the coordinates of
the text in the page. However, a provider can expose the page margin
information using the following text attributes.

| Attribute | Identifier |
|----|----|
| **MarginBottom** | [**UIA_MarginBottomAttributeId**](uiauto-textattribute-ids.md) |
| **MarginLeading** | [**UIA_MarginLeadingAttributeId**](uiauto-textattribute-ids.md) |
| **MarginTop** | [**UIA_MarginTopAttributeId**](uiauto-textattribute-ids.md) |
| **MarginTrailing** | [**UIA_MarginTrailingAttributeId**](uiauto-textattribute-ids.md) |

 

## Text Alignment Attributes

Information about text alignment such as indentation, tab settings, and
horizontal alignment is available through the following attributes.

| Attribute | Identifier |
|----|----|
| **HorizontalTextAlignment** | [**UIA_HorizontalTextAlignmentAttributeId**](uiauto-textattribute-ids.md) |
| **IndentationFirstLine** | [**UIA_IndentationFirstLineAttributeId**](uiauto-textattribute-ids.md) |
| **IndentationLeading** | [**UIA_IndentationLeadingAttributeId**](uiauto-textattribute-ids.md) |
| **IndentationTrailing** | [**UIA_IndentationTrailingAttributeId**](uiauto-textattribute-ids.md) |
| **Tabs** | [**UIA_TabsAttributeId**](uiauto-textattribute-ids.md) |

 

## Text Color Attributes

The foreground and background text colors are available through the
following text attributes. Both colors are specified as a
[**COLORREF**](https://learn.microsoft.com/en-us/windows/desktop/gdi/colorref)
data type.

| Attribute | Identifier |
|----|----|
| **BackgroundColor** | [**UIA_BackgroundColorAttributeId**](uiauto-textattribute-ids.md) |
| **ForegroundColor** | [**UIA_ForegroundColorAttributeId**](uiauto-textattribute-ids.md) |

 

## Text Decoration Attributes

Text decorations include areas such as bullets, underlining, and
animations. If text includes leading bullets or numbers, the symbol or
text used for the bullet or number should be included in the text
stream, if applicable.

Information about text decorations is available through the following
attributes.

| Attribute | Identifier |
|----|----|
| **AnimationStyle** | [**UIA_AnimationStyleAttributeId**](uiauto-textattribute-ids.md) |
| **BulletStyle** | [**UIA_BulletStyleAttributeId**](uiauto-textattribute-ids.md) |
| **OutlineStyles** | [**UIA_OutlineStylesAttributeId**](uiauto-textattribute-ids.md) |
| **OverlineColor** | [**UIA_OverlineColorAttributeId**](uiauto-textattribute-ids.md) |
| **OverlineStyle** | [**UIA_OverlineStyleAttributeId**](uiauto-textattribute-ids.md) |
| **StrikethroughColor** | [**UIA_StrikethroughColorAttributeId**](uiauto-textattribute-ids.md) |
| **StrikethroughStyle** | [**UIA_StrikethroughStyleAttributeId**](uiauto-textattribute-ids.md) |
| **UnderlineColor** | [**UIA_UnderlineColorAttributeId**](uiauto-textattribute-ids.md) |
| **UnderlineStyle** | [**UIA_UnderlineStyleAttributeId**](uiauto-textattribute-ids.md) |

 

## Text Style Attributes

Information about text styles is available though the following
attributes.

| Attribute | Identifier |
|----|----|
| **CapStyle** | [**UIA_CapStyleAttributeId**](uiauto-textattribute-ids.md) |
| **IsHidden** | [**UIA_IsHiddenAttributeId**](uiauto-textattribute-ids.md) |
| **IsItalic** | [**UIA_IsItalicAttributeId**](uiauto-textattribute-ids.md) |
| **IsReadOnly** | [**UIA_IsReadOnlyAttributeId**](uiauto-textattribute-ids.md) |
| **IsSuperscript** | [**UIA_IsSuperscriptAttributeId**](uiauto-textattribute-ids.md) |
| **IsSubscript** | [**UIA_IsSubscriptAttributeId**](uiauto-textattribute-ids.md) |

 

## Interaction and Selection Attributes

Information about current text selection in the range and focus state is
available though the following attributes.

| Attribute | Identifier |
|----|----|
| **IsActive** | [**UIA_IsActiveAttributeId**](uiauto-textattribute-ids.md) |
| **SelectionActiveEnd** | [**UIA_SelectionActiveEndAttributeId**](uiauto-textattribute-ids.md) |
| **CaretPosition** | [**UIA_CaretPositionAttributeId**](uiauto-textattribute-ids.md) |
| **CaretBidiMode** | [**UIA_CaretBidiModeAttributeId**](uiauto-textattribute-ids.md) |

 

## Related topics

**Conceptual**

[About the UI Automation Text and TextRange Control
Patterns](uiauto-about-text-and-textrange-patterns.md)

[Text and TextRange Control
Patterns](uiauto-implementingtextandtextrange.md)

[Working with Text-based
Controls](uiauto-workingwithtextbasedcontrols.md)

 

 

------------------------------------------------------------------------

