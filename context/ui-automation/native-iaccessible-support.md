# Native IAccessible Support

- 2019-08-23

Feedback

## In this article

Oleacc.dll implements
[**IAccIdentity**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccidentity)
on behalf of
[**OBJID_CLIENT**](object-identifiers.md) [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointers and their immediate simple element children. An
**OBJID_CLIENT** **IAccessible** interface pointer is returned when
[**WM_GETOBJECT**](wm-getobject.md) with *lParam* = **OBJID_CLIENT**
is sent to an **HWND**, which represents the client area of the window
or the control as a whole. The parent of such an **IAccessible**
interface pointer will typically have a role of
[**ROLE_SYSTEM_WINDOW**](object-roles.md) and is the **IAccessible**
object returned when **WM_GETOBJECT** with *lParam* =
[**OBJID_WINDOW**](object-identifiers.md) is sent to an hwnd.

These
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointers typically occur where an Oleacc.dll proxy is
subclassed, or where a simple custom control (such as a container
**IAccessible** plus one level of simple element children) provides a
native **IAccessible** implementation.

More complicated native
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
implementations such as where a hierarchy of **IAccessible**s exists or
where custom object IDs are used must implement
[**IAccIdentity**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccidentity)
themselves.

 

 

------------------------------------------------------------------------

