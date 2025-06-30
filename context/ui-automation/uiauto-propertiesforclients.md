# Retrieving Properties from UI Automation Elements

- 2020-08-19

Feedback

## In this article

Properties on
[**IUIAutomationElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement)
objects contain information about UI elements, usually controls. The
properties of an element are generic; that is, not specific to a control
type. Control-specific properties of an element are exposed by its
control pattern interfaces.

Microsoft UI Automation properties are read-only. To set properties of a
control, you must use the methods of the appropriate control pattern.
For example, use
[**IUIAutomationScrollPattern::Scroll**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationscrollpattern-scroll)
to change the position values of a scrolling window.

To improve performance, property values of controls and control patterns
can be cached when elements are retrieved. For more information, see
[Caching UI Automation Properties and Control
Patterns](uiauto-cachingforclients.md).

This topic contains the following sections.

- [Property IDs](#property-ids)
- [Property Conditions](#property-conditions)
- [Retrieving Properties](#retrieving-properties)
- [Default Property Values](#default-property-values)
- [Related topics](#related-topics)

## Property IDs

Property identifiers are defined in Uiautomationclient.h. They are used
to specify properties when you subscribe to property-changed events,
retrieve property values, and construct property conditions. Property
identifiers also identify the property that has changed when
[**IUIAutomationPropertyChangedEventHandler::HandlePropertyChangedEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationpropertychangedeventhandler-handlepropertychangedevent)
is called.

For a list of UI Automation property identifiers, see [Property
Identifiers](uiauto-entry-propids.md).

## Property Conditions

The property IDs are used in constructing
[**IUIAutomationPropertyCondition**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationpropertycondition)
objects that are used to find UI Automation elements. For example, you
might want to find an element that has a certain name, or all controls
that are enabled. Each property condition specifies a property
identifier and the value that the property must match.

For more information, see the following reference topics:

- [**IUIAutomation::CreatePropertyCondition**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-createpropertycondition)
- [**IUIAutomation::CreatePropertyConditionEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-createpropertyconditionex)
- [**IUIAutomationElement::FindFirst**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-findfirst)
- [**IUIAutomationElement::FindAll**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-findall)

## Retrieving Properties

Some generic properties, and all control pattern properties, are
available as properties on the
[**IUIAutomationElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement)
or control pattern interface and can be retrieved by using an accessor,
such as
[**IUIAutomationElement::CurrentName**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_currentname)
or
[**CachedDockPosition**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationdockpattern-get_cacheddockposition).

In addition, any current or cached property (other than control pattern
properties) can be retrieved by using one of the following methods:

- [**GetCurrentPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpropertyvalue)
- [**GetCurrentPropertyValueEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpropertyvalueex)
- [**GetCachedPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpropertyvalue)
- [**GetCachedPropertyValueEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcachedpropertyvalueex)

These methods offer slightly better performance and access to the full
range of properties. However, values are returned in
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)
structures, whereas the individual property accessors cast the value to
the appropriate type.

## Default Property Values

If a UI Automation provider does not implement a property, UI Automation
can supply a default value. For example, if the provider for a control
does not support the property identified by
[**UIA_HelpTextPropertyId**](uiauto-automation-element-propids.md), UI
Automation returns an empty string. Similarly, if the provider does not
support the property identified by
[**UIA_IsDockPatternAvailablePropertyId**](uiauto-control-pattern-availability-propids.md),
UI Automation returns **FALSE**.

The difference between
[**IUIAutomationElement::GetCurrentPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpropertyvalue)
and
[**GetCurrentPropertyValueEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getcurrentpropertyvalueex)
(and between similar pairs of methods) is that the "Ex" method can
specify that no default value is to be returned. In this case, the
return value is a special unique constant, indicating that the property
is not supported. On receiving this value, the application can supply
its own value or simply ignore the property.

## Related topics

**Conceptual**

[UI Automation Properties Overview](uiauto-propertiesoverview.md)

[Property Identifiers](uiauto-entry-propids.md)

 

 

------------------------------------------------------------------------

