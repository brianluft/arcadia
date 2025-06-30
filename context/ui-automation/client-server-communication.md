# Client/Server Communication

- 2020-01-24

Feedback

## In this article

The [WinEvents](winevents-overview.md) mechanism provides a way for
servers to communicate easily with Microsoft Active Accessibility
clients. Clients often collect information by reacting to WinEvents (for
example, following focus), but they are free to request information from
a server at any time.

To request information for an accessible object that generates a
WinEvent, a client must process the event and establish a connection
with the relevant accessible object. To do this, the client performs the
following six steps:

- A server calls
  [**NotifyWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-notifywinevent)
  to generate a WinEvent notification for each change to its user
  interface elements.
- The WinEvent management code in USER determines if any client
  applications have registered a WinEvent [*hook
  function*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
  using
  [**SetWinEventHook**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-setwineventhook)
  and calls the registered callback function.
- In its callback function, the client requests access to the object
  that generated the event by calling
  [**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent)
  or other accessible object retrieval functions. For more information,
  see [Retrieving an IAccessible
  Object](retrieving-an-iaccessible-object.md).
- This Microsoft Active Accessibility API sends the server application a
  [**WM_GETOBJECT**](wm-getobject.md) message to retrieve the
  accessible object.
- In response to [**WM_GETOBJECT**](wm-getobject.md), the server
  application either returns zero or returns a value that acts as a
  one-time reference to the object that generated the event.
- If the server returns zero, Microsoft Active Accessibility creates a
  proxy object and gives its address to the client. Otherwise, Microsoft
  Active Accessibility uses this reference to retrieve the address of an
  object interface such as
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
  or [**IDispatch**](idispatch-interface.md), and gives that address
  to the client.

Once the client has an interface address, it can call the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties and methods of the accessible object to retrieve information.

## In this section

- [WinEvents and Active Accessibility](winevents-overview.md)
- [How WM_GETOBJECT Works](how-wm-getobject-works.md)
- [Retrieving an IAccessible
  Object](retrieving-an-iaccessible-object.md)

 

 

------------------------------------------------------------------------

