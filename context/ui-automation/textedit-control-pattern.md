# TextEdit Control Pattern

- 2020-08-19

Feedback

## In this article

Introduces guidelines and conventions for implementing
[**ITextEditProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itexteditprovider),
including information about properties and methods. The **TextEdit**
control pattern is used for programmatic access to a control that
modifies text, for example a control that performs auto-correction or
enables input composition.

Note

Implementation notes in this topic refer to APIs that come from Text
Services Framework (TSF). For more info about TSF and the API reference,
see [Text Services
Framework](https://learn.microsoft.com/en-us/windows/desktop/TSF/text-services-framework).

## Required Members for **ITextEditProvider**

These properties and methods are required for implementing the
[**ITextEditProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itexteditprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**GetActiveComposition**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itexteditprovider-getactivecomposition) | Method | Returns the range of the current conversion (none if there is no conversion). Return the active composition (in TSF, this is the range marked by **GUID_PROP_COMPOSING**). For example with the Microsoft Japanese Input Method Editor (IME), this would be the full underlined text. |
| [**GetConversionTarget**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itexteditprovider-getconversiontarget) | Method | Returns the current conversion target range (none if no conversion). In TSF, this is the range of characters marked as **TF_ATTR_TARGET_NOTCONVERTED** or **TF_ATTR_TARGET_CONVERTED** from the **TF_DISPLAYATTRIBUTE** structure. |

The **TextEditTextChanged** and **ConversionTargetChanged** events are
required to be raised by Microsoft UI Automation elements supporting the
**TextEdit** pattern.

### **TextEditTextChanged**

- Use the
  [**UiaRaiseTextEditTextChangedEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCoreApi/nf-uiautomationcoreapi-uiaraisetextedittextchangedevent)
  function to raise the **TextEditTextChanged** event.
- The following table lists the cases when you should raise the event
  and the
  [**UiaRaiseTextEditTextChangedEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCoreApi/nf-uiautomationcoreapi-uiaraisetextedittextchangedevent)
  parameters to use.

[TABLE]

### **ConversionTargetChanged**

- **ConversionTargetChanged** occurs when conversion target changes from
  one target to another.
- Use the
  [**UiaRaiseAutomationEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCoreApi/nf-uiautomationcoreapi-uiaraiseautomationevent)
  function to raise the **ConversionTargetChanged** event (pass the
  [**UIA_TextEdit_ConversionTargetChangedEventId**](https://www.bing.com/search?q=**UIA_TextEdit_ConversionTargetChangedEventId**)
  event identifier).
- **ConversionTargetChanged** should not be raised when the content of
  the target changes. If the target change occurs simultaneous with a
  composition change, the target change event must be raised after any
  composition events have already been raised.
- In TSF, the conversion target is defined by the value
  **TF_ATTR_TARGET_CONVERTED** being set from the
  **TF_DISPLAYATTRIBUTE** structure. Changes can be monitored using
  **OnEndEdit**.

## Related topics

**Conceptual**

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

------------------------------------------------------------------------

