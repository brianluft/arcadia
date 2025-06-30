# Client Guidelines

- 2020-01-24

Feedback

## In this article

Client developers should use the following functionality to get
information about the user interface elements:

- To get an
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
  interface to objects, call
  [**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow),
  [**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint),
  or
  [**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent).
- To examine and manipulate accessible objects, use the
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
  properties and methods.
- To receive [WinEvents](winevents-overview.md), call
  [**SetWinEventHook**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-setwineventhook)
  to register a WinEvent callback function for those events that are
  relevant to the client application.

## In this section

- [How Clients Obtain Child IDs](how-clients-obtain-child-ids.md)

 

 

------------------------------------------------------------------------

