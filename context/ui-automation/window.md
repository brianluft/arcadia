# Window (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Window** objects for purposes of MSAA UI Element
Reference. How to create **Window** objects in various UI frameworks is
not described here. See the API reference documentation for the UI
framework you're using.

Microsoft Active Accessibility creates a generic window object as a
container for another object. Client developers do not convey the
information from window objects to end users because these objects do
not contain useful information.

If a server application creates a custom control, Microsoft Active
Accessibility creates a window object that contains the custom control,
but the server creates an accessible object to provide information about
the contents of the control. The system generates object-level events
for the window object, but the server must send events for the
accessible object that provides information about the control.

## IAccessible Methods

The window object supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

The window object supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

The events [**EVENT_SYSTEM_DRAGDROPSTART**](event-constants.md),
[**EVENT_SYSTEM_DRAGDROPEND**](event-constants.md),
[**EVENT_OBJECT_HIDE**](event-constants.md), and
[**EVENT_OBJECT_PARENTCHANGE**](event-constants.md) are not sent by
the window object. This is a known issue and is being addressed.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

