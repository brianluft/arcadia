# Server Guidelines

- 2019-08-23

Feedback

## In this article

For Microsoft Active Accessibility to work as designed, servers must
provide accessibility information to clients.

To implement
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible),
server developers must follow this basic process.

1.  Create accessible objects by implementing the
    [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
    properties and methods for your custom user interface elements and
    for your application's client. Be sure to provide a dual interface
    that supports both **IAccessible** and
    [**IDispatch**](idispatch-interface.md) so that clients written in
    Microsoft Visual Basic and various scripting languages can get
    information about the objects.
2.  Call
    [**NotifyWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-notifywinevent)
    to notify clients of changes to your custom user interface elements.
3.  Handle [**WM_GETOBJECT**](wm-getobject.md) to provide access to
    your accessible objects.

For suggestions and guidelines for designing accessible objects, see
[Developer's Guide for Active Accessibility
Servers](developer-s-guide-for-active-accessibility-servers.md).

## In this section

- [How Servers Implement Child
  IDs](how-servers-implement-child-ids.md)

 

 

------------------------------------------------------------------------

