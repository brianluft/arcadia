# CustomNavigation Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing the
**ICustomNavigationProvider** interface, including information about
properties and methods. The **CustomNavigation** control pattern is used
to enable custom navigation between controls in hierarchy-like
structures such as list items, bulleted lists, numbered lists and
headings. This enables providers to describe structures or define the
navigable relationships using the element alone and not just the
containing control.

For examples of controls that implement this control pattern, see
[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **ICustomNavigationProvider**](#required-members-for-icustomnavigationprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **CustomNavigation** provider, note the following
guidelines and conventions:

- Property values for **PositionInSet**, **SizeOfSet**, and **Level**
  are one-based integer values.
- **ICustomNavigationProvider** does not provide for active manipulation
  of the control such as moving positions, adding and removing items, or
  promoting and demoting levels.
- Controls that implement **ICustomNavigationProvider** typically have a
  hierarchical structure, but can skip levels by using the **Navigate**
  method. The properties **PositionInSet**, **SizeOfSet**, and **Level**
  are required on the pattern.

## Required Members for **ICustomNavigationProvider**

The following properties are required for implementing the
**ICustomNavigationProvider** interface.

| Required members | Member type | Notes |
|----|----|----|
| [**CachedLevel**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement4-get_cachedlevel) | Property | Located on [**IUIAutomationElement4**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement4) interface. |
| [**CachedPositionInSet**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement4-get_cachedpositioninset) | Property | Located on [**IUIAutomationElement4**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement4) interface. |
| [**CachedSizeOfSet**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement4-get_cachedsizeofset) | Property | Located on [**IUIAutomationElement4**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement4) interface. |
| [**CurrentLevel**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement4-get_currentlevel) | Property | Located on [**IUIAutomationElement4**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement4) interface. |
| [**CurrentPositionInSet**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement4-get_currentpositioninset) | Property | Located on [**IUIAutomationElement4**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement4) interface. |
| [**CurrentSizeOfSet**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement4-get_currentsizeofset) | Property | Located on [**IUIAutomationElement4**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement4) interface. |
| [**Navigate**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementproviderfragment-navigate) | Method | None |

 

This control pattern has no associated methods or events.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[ListItem Control](uiauto-supportlistitemcontroltype.md)

[HeaderItem Control](uiauto-supportheaderitemcontroltype.md)

[DataItem Control](uiauto-supportdataitemcontroltype.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

 

 

------------------------------------------------------------------------

