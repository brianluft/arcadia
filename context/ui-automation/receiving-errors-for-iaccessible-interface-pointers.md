# Receiving Errors for IAccessible Interface Pointers

- 2019-08-23

Feedback

## In this article

This topic describes situations in which you might receive an error for
an
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointer. **IAccessible** functions can return errors for
**IAccessible** interface pointers when a user closes an application
that the object belongs to, or if a user dismisses a control through the
user interface.

## User Closes an Application

If a user closes the application that contains an object to which the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointer was pointing, then all future calls to that object
will return an error code. The error, such as **CO_E_OBJNOTCONNECTED**,
will indicate that the object does not exist anymore. This applies to
all **IAccessible** interface pointers.

## User Dismisses a Control

If a user dismisses a control (for example, by pressing a push button),
clients can still call
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods and properties on this object because the object has not been
released. However, future calls will receive error messages.

This situation applies to the following functions and methods:

- [**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent)
- [**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint)
- [**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow)
- [**IAccessible::accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**IAccessible::accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**IAccessible::get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus)
- [**IAccessible::get_accSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accselection)

 

 

------------------------------------------------------------------------

