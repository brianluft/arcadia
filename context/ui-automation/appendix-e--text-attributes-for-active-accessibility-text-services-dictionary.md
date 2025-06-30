# Appendix E: Text Attributes for Active Accessibility Text Services Dictionary

- 2020-08-19

Feedback

## In this article

This appendix provides information about text attributes that are
defined in
[**IAccDictionary**](https://learn.microsoft.com/en-us/windows/desktop/api/msaatext/nn-msaatext-iaccdictionary).
It is organized as a series of tables. Each table includes information
about a specific category of attributes. These categories are actually
nested, but are separated below so that you can see the attributes.

Note

Active Accessibility Text Services is deprecated. Please see [Microsoft
Windows Text Services
Framework](https://learn.microsoft.com/en-us/windows/win32/tsf/text-services-framework)
for more information on advanced text input and natural language
technologies.

Each entry in a table provides an attribute name and friendly name,
type, Cascading Style Sheets (CSS) equivalent, Text Object Model (TOM)
equivalent, and any additional comments where appropriate. The TOM
equivalent column provides information about the TOM method used with
the attribute (part of the
[**ITextFont**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextfont),
[**ITextRange**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextrange),
or
[**ITextPara**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextpara)
interfaces). The information prior to each table indicates which
interface supports the attributes; the information in the TOM equivalent
table indicates the name of the method. Each entry in the TOM equivalent
column is associated with two methods. For example, the Name entry is
associated with the **GetName** and **SetName** methods.

For more information about these interfaces, see the [Text Object
Model](https://learn.microsoft.com/en-us/windows/win32/controls/text-object-model)
documentation in the Windows Software Development Kit (SDK).

## Font

The attributes in the following table are associated with general font
attributes. The TOM equivalent is the
[**ITextFont**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextfont)
interface.

[TABLE]

## Font_Style

The attributes in the following table address font style attributes (for
example, whether the text is set in bold or italic). The TOM equivalent
is the
[**ITextFont**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextfont)
interface.

[TABLE]

## Font_Style_Animation

The attributes in the following table address font animation. The TOM
equivalent is the
[**ITextFont**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextfont)
interface.

[TABLE]

## Font_Style_Underline

The attributes in the following table address underline styles for
fonts. The TOM equivalent is the
[**ITextFont**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextfont)
interface.

[TABLE]

## Font_Style_Strikethrough

The attributes in the following table address strikethrough styles for
fonts.

[TABLE]

## Font_Style_Overline

The attributes in the following table address overline styles for fonts.

[TABLE]

## Text

The attributes in the following table address general text formatting
attributes.

[TABLE]

## Text_Alignment

The attributes in the following table address text alignment. The TOM
equivalent is the
[**ITextPara**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextpara)
interface.

[TABLE]

## Text_Para

The attributes in the following table address formatting for paragraphs.
The TOM equivalent is the
[**ITextPara**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextpara)
interface.

[TABLE]

## Text_Para_lineSpacing

The attributes in the following table address line spacing in
paragraphs. The TOM equivalent is the
[**ITextPara**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextpara)
interface.

[TABLE]

## Text_List

The attributes in the following table address lists and levels of text
lists. The TOM equivalent is the
[**ITextPara**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextpara)
interface.

| Attribute name, Friendly name | Type | CSS equivalent | TOM equivalent | Comment |
|----|----|----|----|----|
| Text_List_LevelIndex, | VT_I4 | Not supported | ListLevelIndex | Where 1 is the outermost list, 2 is the next level, and so on |

## Text_List_Type

The attributes in the following table address list styles for text. The
TOM equivalent is the
[**ITextPara**](https://learn.microsoft.com/en-us/windows/desktop/api/tom/nn-tom-itextpara)
interface.

[TABLE]

## App

[TABLE]

------------------------------------------------------------------------

