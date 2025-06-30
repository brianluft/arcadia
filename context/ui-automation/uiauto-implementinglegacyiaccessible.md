# LegacyIAccessible Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for using
[**ILegacyIAccessibleProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ilegacyiaccessibleprovider),
including information about properties, methods, and events. The
**LegacyIAccessible** control pattern is supported by the Microsoft
Active Accessibility to Microsoft UI Automation Proxy.

Application and control providers never implement the
[**ILegacyIAccessibleProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ilegacyiaccessibleprovider)
interface.

The **LegacyIAccessible** control pattern exposes the
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
interface to UI Automation clients, enabling them to access the
underlying
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
implementation for certain UI elements. However,
**IUIAutomationLegacyIAccessiblePattern** does not support methods that
are obsolete or that are redundant with the UI Automation features.

This topic contains the following sections:

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Members of the **LegacyIAccessible** Control
  Pattern](#members-of-the-legacyiaccessible-control-pattern)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

No application or control implements
[**ILegacyIAccessibleProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ilegacyiaccessibleprovider).
The UI Automation framework automatically supplies the provider
implementation for a native Microsoft Active Accessibility server.

The **LegacyIAccessible** control pattern is not available for controls
based on UI Automation.

## Members of the **LegacyIAccessible** Control Pattern

The following properties, methods, and events are members of the
**LegacyIAccessible** control pattern. The notes are for UI Automation
clients.

| Members | Member type | Notes |
|----|----|----|
| [**ChildId**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_childid) | Property | Returns **CHILDID_SELF** (0) for a non-child object. |
| [**DefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_defaultaction) | Property | None |
| [**Description**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_description) | Property | None |
| [**Help**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_help) | Property | None |
| [**KeyboardShortcut**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_keyboardshortcut) | Property | None |
| [**Name**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_name) | Property | None |
| [**Role**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_role) | Property | Use the [**GetRoleText**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-getroletexta) function to retrieve localized string. |
| [**GetSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-getselection) | Method | Retrieves an [**IUIAutomationElementArray**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelementarray) interface pointer. |
| [**State**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_state) | Property | Use the [**GetStateText**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-getstatetexta) function to retrieve localized string. |
| [**Value**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-get_value) | Property | None |
| [**DoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-dodefaultaction) | Method | None |
| [**GetIAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-getiaccessible) | Method | None |
| [**Select**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-select) | Method | The selection flag is a Microsoft Active Accessibility**SELFLAG** value. For more information, see [SELFLAG Constants](selflag.md). |
| [**SetValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ilegacyiaccessibleprovider-setvalue) | Method | None |

 

This control pattern has no associated events.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

