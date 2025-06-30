# ScrollItem Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing
[**IScrollItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollitemprovider),
including information about methods. The **ScrollItem** control pattern
is used to support individual child controls of containers that
implement
[**IScrollProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollprovider).
The existence of the **ScrollItem** control pattern on a control does
not imply that its container or any ancestor must implement the
**Scroll** control pattern.

When the container does implement the **Scroll** control pattern, the
**ScrollItem** control pattern acts as a communication channel between a
child control and its container to ensure that the container can change
the currently visible content (or region) within its viewport to display
the child control. For examples of controls that implement this control
pattern, see [Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **IScrollItemProvider**](#required-members-for-iscrollitemprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **ScrollItem** control pattern, note the following
guidelines and conventions:

- Items contained within a
  [Window](uiauto-supportwindowcontroltype.md) or **Canvas** control
  are not required to implement the
  [**IScrollItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollitemprovider)
  interface. As an alternative, however, they must expose a valid
  location for the
  [**IUIAutomationElement::CurrentBoundingRectangle**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_currentboundingrectangle)
  (or
  [**CachedBoundingRectangle**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_cachedboundingrectangle))
  property. This will allow a Microsoft UI Automation client application
  to use the
  [**IUIAutomationScrollPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationscrollpattern)
  control pattern methods on the container to display the child item.

## Required Members for **IScrollItemProvider**

The following method is required for implementing the
[**IScrollItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollitemprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**ScrollIntoView**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iscrollitemprovider-scrollintoview) | Method | None |

 

This control pattern has no associated properties or events.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[Selection Control Pattern](uiauto-implementingselection.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

