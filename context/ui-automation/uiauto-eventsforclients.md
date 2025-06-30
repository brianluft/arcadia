# Subscribing to UI Automation Events

- 2019-08-23

Feedback

## In this article

Microsoft UI Automation allows clients to subscribe to events of
interest. This capability improves performance by eliminating the need
to continually poll the UI elements in the system to see if any
information, structure, or state has changed.

Efficiency is also improved by the ability to listen for events only
within a defined scope. For example, a client can listen for selection
changes on an item in a list, on the list itself, or on an entire dialog
box.

Note

Do not assume that all possible events are raised by a UI Automation
provider. For example, not all property changes cause events to be
raised by the standard proxy providers for Windows Forms and Microsoft
Win32 controls.

 

For a broader view of UI Automation events, see [UI Automation Events
Overview](uiauto-eventsoverview.md).

Note

Before implementing an event handler, you should be familiar with the
threading issues described in [Understanding Threading
Issues](uiauto-threading.md).

 

This topic contains the following sections.

- [Registering Event Handlers](#registering-event-handlers)
- [Examples](#examples)
- [Related topics](#related-topics)

## Registering Event Handlers

Client applications subscribe to events of a particular kind by
registering an event handler, using one of the following
[**IUIAutomation**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomation)
methods.

| Subscription Method | Event Type | Callback Interface |
|----|----|----|
| [**AddFocusChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addfocuschangedeventhandler) | Focus change | [**IUIAutomationFocusChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationfocuschangedeventhandler) |
| [**AddPropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandler), [**AddPropertyChangedEventHandlerNativeArray**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandlernativearray) | Property change | [**IUIAutomationPropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationpropertychangedeventhandler) |
| [**AddStructureChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addstructurechangedeventhandler) | Structure change | [**IUIAutomationStructureChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationstructurechangedeventhandler) |
| [**AddNotificationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation5-addnotificationeventhandler) | Notification | [**IUIAutomationNotificationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationnotificationeventhandler) |
| [**AddAutomationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addautomationeventhandler) | Other events | [**IUIAutomationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationeventhandler) |

 

When a client adds an event handler for all descendants
([**TreeScope_Descendants**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/ne-uiautomationclient-treescope)),
UI Automation adds only one handler for the root of sub-tree, and the
handler listens across all descendents. UI Automation does not add event
handlers recursively.

When a client calls the
[**IUIAutomation::RemoveAllEventHandlers**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-removealleventhandlers)
method, UI Automation removes all event handlers from the client
process.

To receive and handle events, you implement an event-handling object
that exposes a callback interface, and you must register the object by
calling an event registration method such as
[**IUIAutomation::AddPropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandler).
The callback interface has a single method; UI Automation calls this
method when the event is processed.

On shutdown, or when UI Automation events are no longer of interest to
the application, UI Automation clients should call one or more of the
following
[**IUIAutomation**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomation)
methods.

Note

A UI Automation client should not use multiple threads to add or remove
event handlers. Unexpected behavior can result if one event handler is
being added or removed while another is being added or removed in the
same client process.

 

| Method | Description |
|----|----|
| [**RemoveAutomationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-removeautomationeventhandler) | Unregisters an event handler that was registered by using [**AddAutomationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addautomationeventhandler). |
| [**RemoveFocusChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-removefocuschangedeventhandler) | Unregisters an event handler that was registered by using [**AddFocusChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addfocuschangedeventhandler). |
| [**RemovePropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-removepropertychangedeventhandler) | Unregisters an event handler that was registered by using [**AddPropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandler) or [**AddPropertyChangedEventHandlerNativeArray**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandlernativearray). |
| [**RemoveStructureChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-removestructurechangedeventhandler) | Unregisters an event handler that was registered by using [**AddStructureChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addstructurechangedeventhandler). |
| [**RemoveNotificationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation5-removenotificationeventhandler) | Unregisters an event handler that was registered by using [**AddNotificationEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation5-addnotificationeventhandler). |
| [**RemoveAllEventHandlers**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-removealleventhandlers) | Unregisters all registered event handlers. |

 

It is possible for an event to be delivered to an event handler after
the handler has been unsubscribed, if the event is received
simultaneously with the request to unsubscribe the event. The best
practice is to follow the Component Object Model (COM) standard and
avoid destroying the event handler object until its reference count has
reached zero. Destroying an event handler immediately after
unsubscribing for events may result in an access violation if an event
is delivered late.

## Examples

For code examples that show how to handle UI Automation events, see [How
to Implement Event
Handlers](uiauto-howto-implement-event-handlers.md).

## Related topics

**Conceptual**

[UI Automation Events Overview](uiauto-eventsoverview.md)

[Understanding Threading Issues](uiauto-threading.md)

 

 

------------------------------------------------------------------------

