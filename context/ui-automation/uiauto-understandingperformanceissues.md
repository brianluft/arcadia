# Understanding Performance Issues When Using the Text and TextRange Control Patterns

- 2023-01-11

Feedback

## In this article

This topic describes performance issues associated with using the
[**Text**](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationclient/nn-uiautomationclient-iuiautomationtextpattern)
and
[**TextRange**](https://learn.microsoft.com/en-us/windows/win32/api/uiautomationclient/nn-uiautomationclient-iuiautomationtextrange)
control patterns.

The
[**IUIAutomationTextPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtextpattern)
and
[**IUIAutomationTextRange**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtextrange)
interfaces rely on cross-process calls—they do not provide a caching
mechanism to improve performance when retrieving or processing textual
content.

A client application can improve performance by using the
[**IUIAutomationTextRange::GetText**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationtextrange-gettext)
method to retrieve moderately sized blocks of text. For example, using
**GetText** to retrieve single characters will incur a cross-process
performance hit for each character, whereas not specifying a maximum
length when calling **GetText** will incur one cross-process hit, but
can have high latency depending on the size of the text range.

## Related topics

[Working with Text-based
Controls](uiauto-workingwithtextbasedcontrols.md), [UI Automation
Support for Textual
Content](uiauto-ui-automation-textpattern-overview.md), [About the
Text and TextRange Control
Patterns](uiauto-about-text-and-textrange-patterns.md), [UI Automation
Client Programmer's Guide](uiauto-clientportal.md)

For UI Automation Providers, see [Text and TextRange Control
Patterns](uiauto-implementingtextandtextrange.md)

------------------------------------------------------------------------

