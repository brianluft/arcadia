# Getting an Accessible Object Interface Pointer

- 2020-08-19

Feedback

## In this article

Microsoft Active Accessibility client applications retrieve interface
pointers to accessible objects by using one of the following functions.

**AccessibleObjectFromEvent**

Many clients look up information about specific accessible objects that
generate events. Because the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface is the "gateway" to accessible objects, clients must have an
easy way to associate [WinEvents](winevents-overview.md) with the
**IAccessible** interface of the object generating the events. Microsoft
Active Accessibility provides the
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent)
function specifically for this purpose.

Note

Clients with [in-context hook functions](in-context-hook-functions.md)
must call the
[IsWindow](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-iswindow)
function before calling
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent).

 

The
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent)
function accepts much of the same information that a client's [*hook
function*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
receives. When a client hook function receives an event notification, it
passes the appropriate parameters from events to
**AccessibleObjectFromEvent**.

The function retrieves either the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface of the user interface element that generated the event or the
interface of the element's parent object. If the parent object's
interface pointer is returned, the client calls the parent's properties
and methods to obtain information about the child element that generated
the event.

**AccessibleObjectFromPoint**

To retrieve the address of an object's
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface at a specified point on the screen, clients use the
[**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint)
function.

**AccessibleObjectFromWindow**

To retrieve an object's
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface from a window handle, clients use the
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow)
function.

It is possible that servers return distinct interface pointers for the
same user interface element each time the
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent),
[**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint),
or
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow)
function is called. To determine if two pointers refer to the same user
interface element, client developers must compare
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties of the object, not pointers.

 

 

------------------------------------------------------------------------

