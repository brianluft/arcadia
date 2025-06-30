# Cursor (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes cursors for purposes of MSAA UI Element Reference.
How to use cursors in various UI frameworks is not described here. See
the API reference documentation for the UI framework you're using.

 

A cursor is a small picture whose location on the screen is controlled
by a pointing device, such as a mouse, pen, or trackball. When the user
moves the pointing device, the Windows operating system moves the
cursor.

## IAccessible Methods

A cursor supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)

## IAccessible Properties

A cursor supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

- [**get_accChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount)—The
  **ChildCount** property is zero.

- [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname)—Developers
  can create custom cursors or use the predefined cursors that are
  identified by their cursor ID. The **Name** property of the cursor
  depends on its shape and is one of the following:

  | Cursor shape    | Name              |
  |-----------------|-------------------|
  | Custom cursor   | "Unknown"         |
  | IDC_ARROW       | "Normal"          |
  | IDC_IBEAM       | "Edit"            |
  | IDC_WAIT        | "Wait"            |
  | IDC_CROSS       | "Graphic"         |
  | IDC_UPARROW     | "Up"              |
  | IDC_SIZENWSE    | "NWSE size"       |
  | IDC_SIZENESW    | "NESW size"       |
  | IDC_SIZEWE      | "Horizontal size" |
  | IDC_SIZENS      | "Vertical size"   |
  | IDC_SIZEALL     | "Move"            |
  | IDC_NO          | "Forbidden"       |
  | IDC_APPSTARTING | "App start"       |
  | IDC_HELP        | "Help"            |

   

- [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole)—The
  **Role** property is [**ROLE_SYSTEM_CURSOR**](object-roles.md).

- [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate)—The
  **State** property is a combination of one or more of the following
  [values](object-state-constants.md):

  [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \|
  [**STATE_SYSTEM_FLOATING**](object-state-constants.md)

## Notes

- Unlike other UI elements, the cursor object does not have an
  associated window handle. To obtain access to the cursor object,
  clients must set a
  [*WinEventProc*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
  and wait for the cursor object to generate events.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

 

 

------------------------------------------------------------------------

