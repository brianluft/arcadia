# Object Identifiers (Winuser.h)

- 2021-03-22

Feedback

## In this article

This topic describes the Microsoft Active Accessibility object
identifiers, 32-bit values that identify *categories* of accessible
objects within a window. Microsoft Active Accessibility servers and
Microsoft UI Automation providers use the object identifiers to
determine the object to which a [**WM_GETOBJECT**](wm-getobject.md)
message request refers.

Clients receive these values in their
[*WinEventProc*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
callback function and use them to identify parts of a window. Servers
use these values to identify the corresponding parts of a window when
calling
[**NotifyWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-notifywinevent)
or when responding to the [**WM_GETOBJECT**](wm-getobject.md) message.

Servers can define custom object IDs to identify other categories of
objects within their applications. Custom object IDs must be assigned
positive values because Microsoft Active Accessibility reserves zero and
all negative values for the following standard object identifiers.

The following constants are defined in winuser.h:

[TABLE]

## Requirements

[TABLE]

------------------------------------------------------------------------

