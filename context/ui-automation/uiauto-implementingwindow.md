# Window Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing
[**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider),
including information about properties, methods, and events. The
**Window** control pattern supports controls that provide fundamental
window-based functionality within a traditional GUI.

Examples of controls that must implement this control pattern include
top-level application windows, multiple-document interface (MDI) child
windows, resizable split pane controls, modal dialogs and balloon help
windows. For examples of controls that implement this control pattern,
see [Control Pattern Mapping for UI Automation
Clients](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **IWindowProvider**](#required-members-for-iwindowprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **Window** control pattern, note the following
guidelines and conventions:

- To support the ability to modify both window size and screen position
  using Microsoft UI Automation, a control must implement
  [**ITransformProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itransformprovider)
  in addition to
  [**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider).
- Controls that contain title bars, and title bar elements that enable
  the control to be moved, resized, maximized, minimized, or closed, are
  typically required to implement
  [**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider).
- Controls such as tooltip pop-ups and combo-box or menu drop-downs do
  not typically implement
  [**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider).
- Balloon help windows are differentiated from basic tooltip pop-ups by
  the provision of a window-like **Close** button.
- Full-screen mode is not supported by
  [**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider)
  as it is feature-specific to an application and is not typical window
  behavior.

## Required Members for **IWindowProvider**

The following properties, methods, and events are required for
implementing the
[**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**WindowInteractionState**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-get_windowinteractionstate) | Property | Is not guaranteed to be **WindowInteractionState_ReadyForUserInteraction** |
| [**IsModal**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-get_ismodal) | Property | None |
| [**IsTopmost**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-get_istopmost) | Property | None |
| [**CanMaximize**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-get_canmaximize) | Property | None |
| [**CanMinimize**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-get_canminimize) | Property | None |
| [**WindowVisualState**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-get_windowvisualstate) | Property | None |
| [**Close**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-close) | Method | None |
| [**SetVisualState**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-setvisualstate) | Method | None |
| [**WaitForInputIdle**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iwindowprovider-waitforinputidle) | Method | None |
| [**UIA_Window_WindowClosedEventId**](uiauto-event-ids.md) | Event | None |
| [**UIA_Window_WindowOpenedEventId**](uiauto-event-ids.md) | Event | None |

 

## Related topics

**Conceptual**

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[Control Pattern Mapping for UI Automation
Clients](uiauto-controlpatternmapping.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

