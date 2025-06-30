# Accessing Spreadsheet Content

- 2020-08-19

Feedback

## In this article

A text-based control that contains spreadsheet content can enable
clients to access the content by supporting the
[Spreadsheet](uiauto-implementingspreadsheet.md) and
[SpreadsheetItem](uiauto-implementingspreadsheetitem.md) control
patterns. This topic describes how Microsoft UI Automation client
applications can access the content of a spreadsheet.

To determine whether a text-based control supports the
[Spreadsheet](uiauto-implementingspreadsheet.md) and
[SpreadsheetItem](uiauto-implementingspreadsheetitem.md) control
patterns, first retrieve the
[**IUIAutomationElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement)
interface for the control (see [Obtaining UI Automation
Elements](uiauto-obtainingelements.md).) Next, call the
[**IUIAutomationElement::GetCurrentPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpattern)
method, specifying a control pattern identifier of
[**UIA_SpreadsheetPatternId**](uiauto-controlpattern-ids.md) or
[**UIA_SpreadsheetItemPatternId**](uiauto-controlpattern-ids.md), and
a variant that receives TRUE if the control supports the particular
control pattern.

To access the spreadsheet content, retrieve the
[**IUIAutomationSpreadsheetPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationspreadsheetpattern)
interface by calling
[**IUIAutomationElement::GetCurrentPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpattern)
method and specifying
[**UIA_SpreadsheetPatternId**](uiauto-controlpattern-ids.md) as the
control pattern identifier. Next, use the
[**IUIAutomationSpreadsheetPattern::GetItemByName**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nf-uiautomationclient-iuiautomationspreadsheetpattern-getitembyname)
method to get the
[**IUIAutomationSpreadsheetItem**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationspreadsheetitempattern)
interface for a particular spreadsheet item (typically a cell). Use the
properties and methods of the **IUIAutomationSpreadsheetItem** interface
to retrieve the formula for the cell, and any annotations associated
with the cell. For more information about annotations, see [Retrieving
Annotations.](uiauto-usingtextrangeobjects.md)

## Related topics

[UI Automation Support for Textual
Content](uiauto-ui-automation-textpattern-overview.md)

[Working with Text-based
Controls](uiauto-workingwithtextbasedcontrols.md)

 

 

------------------------------------------------------------------------

