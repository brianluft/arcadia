# Accessing Microsoft Active Accessibility Servers

- 2019-08-23

Feedback

## In this article

The Microsoft Active Accessibility to UI Automation Proxy is a software
component that enables Microsoft UI Automation clients to interact with
Microsoft Active Accessibility servers that implement the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface natively. The proxy supports the
[LegacyIAccessible](uiauto-implementinglegacyiaccessible.md) control
pattern, and supplies an instance of the
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
interface for each Microsoft Active Accessibility server detected. UI
Automation clients use the methods exposed by
**IUIAutomationLegacyIAccessiblePattern** to access the Microsoft Active
Accessibility properties and objects supported by the server.

If a UI Automation element has an underlying Microsoft Active
Accessibility implementation, a client can obtain an
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
interface pointer for the element by passing the
[**UIA_LegacyIAccessiblePatternId**](uiauto-controlpattern-ids.md)
control pattern ID to one of the following
[**IUIAutomationElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement)
methods:

- [**GetCachedPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpattern)
- [**GetCachedPatternAs**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpatternas)
- [**GetCurrentPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpattern)
- [**GetCurrentPatternAs**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpatternas)

The
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
interface is not available for controls based on UI Automation.

The
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
interface enables UI Automation clients to access the underlying
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
implementation of a Microsoft Active Accessibility element. However, the
interface does not support methods that are obsolete or redundant with
UI Automation features. For example,
**IUIAutomationLegacyIAccessiblePattern** does not have a method that is
equivalent to
[**IAccessible::accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
because the current location of a UI element is available from the UI
Automation BoundingRectangle property.

The
[**IUIAutomationLegacyIAccessiblePattern::GetIAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationlegacyiaccessiblepattern-getiaccessible)
method enables a client to retrieve an
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointer from an UI Automation element. The reverse is also
possible by using the
[**IUIAutomation::ElementFromIAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-elementfromiaccessible)
and
[**IUIAutomation::ElementFromIAccessibleBuildCache**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-elementfromiaccessiblebuildcache)
methods.

[**IUIAutomationLegacyIAccessiblePattern::GetIAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationlegacyiaccessiblepattern-getiaccessible)
returns **NULL** if the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface for the element is provided by a proxy object from OLEACC.dll
or from the UI Automation to Microsoft Active Accessibility Bridge.

## Related topics

**Conceptual**

[UI Automation and Active Accessibility](uiauto-msaa.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

 

 

------------------------------------------------------------------------

