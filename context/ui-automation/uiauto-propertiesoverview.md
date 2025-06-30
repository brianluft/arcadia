# UI Automation Properties Overview

- 2019-08-23

Feedback

## In this article

Microsoft UI Automation providers expose properties on UI Automation
elements. Properties enable client applications to retrieve information
about controls.

UI Automation exposes two different kinds of properties: *automation
element properties*, and *control pattern properties*. The automation
element properties consist of a common set of properties, such as Name,
AcceleratorKey, and ClassName, that are exposed by all UI Automation
elements, regardless of the control type. Most automation element
properties are static values.

Control pattern properties are those that are exposed by a control that
supports a particular control pattern. Each control pattern has a
corresponding set of control pattern properties that the control must
expose. For example, a control that supports the
[Grid](uiauto-implementinggrid.md) control pattern exposes the
ColumnCount and RowCount properties. Most control pattern properties are
dynamic values.

This topic contains the following sections.

- [Property Identifiers](#property-identifiers)
- [Property Values](#property-values)
- [Properties and Events](#properties-and-events)
- [Related topics](#related-topics)

## Property Identifiers

Every property is identified by a **PROPERTYID** numeric value called a
*property identifier* (ID). Providers and clients use the numeric IDs in
method calls such as
[**IRawElementProviderAdviseEvents::AdviseEventAdded**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementprovideradviseevents-adviseeventadded)
and
[**IUIAutomationElement::GetCachedPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpropertyvalue)
to identify property requests. For a detailed description of each UI
Automation property identifier, including the data type and default
value of each property, see [Property
Identifiers](uiauto-entry-propids.md).

## Property Values

All properties are read-only, although some can be changed by using
methods that act on the control, such as
[**IDockProvider::SetDockPosition**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-idockprovider-setdockposition)
(provider) or
[**IUIAutomationDockPattern::SetDockPosition**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationdockpattern-setdockposition)
(client).

For information about retrieving property values, see [Retrieving
Properties from UI Automation
Elements](uiauto-propertiesforclients.md).

## Properties and Events

Closely associated with the properties in UI Automation is the concept
of *property-changed events*. For dynamic properties, a client
application needs a way to know that a property value has changed, so
that it can update its cache of information or react to the new
information in some other way. Clients can register to listen for
property-changed events on any property.

Providers raise events when something in the UI changes. For example, if
a check box is selected or cleared, a property-changed event is raised
by the provider implementation of the
[Toggle](uiauto-implementingtoggle.md) control pattern. Providers can
raise events selectively, depending on whether any clients are listening
for events, or listening for specific events.

Not all property changes raise events; that is entirely up to the
implementation of the UI Automation provider for the element. For
example, the standard proxy providers for list boxes do not raise a
property-changed event when the Selection property changes. In this
case, the application must listen for the event raised when the
selection changes
([**UIA_SelectionItem_ElementSelectedEventId**](uiauto-event-ids.md)).

Clients listen for events by subscribing to them, as described at
[Subscribing to UI Automation Events](uiauto-eventsforclients.md). For
property-changed events in particular, clients must implement
[**IUIAutomationPropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationpropertychangedeventhandler)
and pass the interface to
[**IUIAutomation::AddPropertyChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandler)
or
[**IUIAutomation::AddPropertyChangedEventHandlerNativeArray**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-addpropertychangedeventhandlernativearray).

## Related topics

**Reference**

[**GetCurrentPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpropertyvalue)

[**GetCurrentPropertyValueEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpropertyvalueex)

[**GetCachedPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpropertyvalue)

[**GetCachedPropertyValueEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpropertyvalueex)

**Conceptual**

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Events Overview](uiauto-eventsoverview.md)

 

 

------------------------------------------------------------------------

