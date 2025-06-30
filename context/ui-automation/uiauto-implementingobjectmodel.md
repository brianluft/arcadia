# ObjectModel Control Pattern

- 2020-08-19

Feedback

## In this article

Describes guidelines and conventions for implementing
[**IObjectModelProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-iobjectmodelprovider),
including information about methods. The **ObjectModel** control pattern
is used to expose a pointer to the underlying object model of a
document.

Many applications implement rich object models that add value beyond
what Microsoft UI Automation provides. This control pattern allows a
client to navigate from a UI Automation element into the underlying
object model.

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **IObjectModelProvider**](#required-members-for-iobjectmodelprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **ObjectModel** control pattern, note the
following guidelines and conventions:

- The
  [**IObjectModelProvider::GetUnderlyingObjectModel**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-iobjectmodelprovider-getunderlyingobjectmodel)
  method should return a pointer to the object that is as close as
  possible to the source UI element. For example, in a web browser, a UI
  Automation provider for a single element should return an object model
  pointer for the element. Returning an object model pointer for the
  document root would be far less useful.
- The client of the **ObjectModel** control pattern is expected to have
  the IID for the interface they are seeking, which is why it is enough
  to return a simple
  [**IUnknown**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nn-unknwn-iunknown)
  pointer.
- Because UI Automation marshals the pointer to the client process, the
  provider should expect the client to access the object model using
  standard Component Object Model (COM) practices.

## Required Members for **IObjectModelProvider**

The following method is required for implementing the
[**IObjectModelProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-iobjectmodelprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**GetUnderlyingObjectModel**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-iobjectmodelprovider-getunderlyingobjectmodel) | Method | Returns a COM pointer to the underlying object model. The client is expected to call the [**IUnknown::QueryInterface**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nf-unknwn-iunknown-queryinterface(q)) method to retrieve specific object model pointers. |

 

This control pattern has no associated events.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

