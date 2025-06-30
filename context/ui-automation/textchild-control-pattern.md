# TextChild Control Pattern

- 2020-08-19

Feedback

## In this article

Introduces guidelines and conventions for implementing
[**ITextChildProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextchildprovider),
including information about properties and methods. The **TextChild**
control pattern is used to access an element’s nearest ancestor that
supports the [Text](uiauto-implementingtextandtextrange.md) control
pattern.

For example, suppose text in a document contains an embedded image and a
hyperlink as shown in the following image.

![screen shot showing text containing an embedded image and a
hyperlink](https://learn.microsoft.com/en-us/windows/win32/winauto/images/textchild-pattern.png)

If you use Microsoft UI Automation tools to examine the UI Automation
tree for this document content, it might show a document element with
one child element that represents the image, and another child element
that represents the hyperlink. For example:

![screen shot showing inspect reporting a sample ui automation element
tree](https://learn.microsoft.com/en-us/windows/win32/winauto/images/textchild-pattern-tree.png)

Typically, the document element in the preceding example supports the
[Text](uiauto-implementingtextandtextrange.md) control pattern, but
the two children of the document element do not. If a UI Automation
client application has a reference to the image element or hyperlink
element, the client can use the **TextChild** control pattern as a
convenient way to access the Textcontrol pattern exposed by the
containing document element.

## Implementation Guidelines and Conventions

When implementing the
[**ITextChildProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextchildprovider)
interface, note the following guidelines and conventions:

- The
  [**ITextChildProvider::TextContainer**](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationcore/nf-uiautomationcore-itextchildprovider-get_textcontainer)
  property should specify the nearest ancestor element that supports
  [**ITextProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itextprovider)
  interface, regardless of whether elements higher in the ancestor chain
  also support **ITextProvider**.
- An element should not support both
  the[**ITextProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itextprovider)
  and the
  [ITextChildProvider\*\*](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextchildprovider)
  interface.
- An element that implements
  [**ITextChildProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextchildprovider)
  must be a child, or descendent, of an element that implements
  [**ITextProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextprovider).
  It is not required that this element also implement the [Text control
  pattern](https://learn.microsoft.com/en-us/windows/desktop/WinAuto/uiauto-implementingtextandtextrange).
- The
  [**ITextChildProvider::TextRange**](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationcore/nf-uiautomationcore-itextchildprovider-get_textrange)
  property should specify the same text range as the one that the
  containing text provider element returns when its
  [**ITextProvider::RangeFromChild**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itextprovider-rangefromchild)
  function is called with the text child element as the enclosed child
  element.

## Required Members for **ITextChildProvider**

These properties and methods are required for implementing the
[**ITextChildProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextchildprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**TextContainer**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-itextchildprovider-get_textcontainer) | Property | None |
| [**TextRange**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-itextchildprovider-get_textrange) | Property | None |

 

This control pattern has no associated methods or events.

## Related topics

**Conceptual**

- [Control Types and Their Supported Control
  Patterns](uiauto-controlpatternmapping.md)
- [UI Automation Control Patterns
  Overview](uiauto-controlpatternsoverview.md)
- [UI Automation Tree Overview](uiauto-treeoverview.md)

------------------------------------------------------------------------

