# List-View Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **List-View Control** objects for purposes of MSAA
UI Element Reference. How to create **List-View Control** objects in
various UI frameworks is not described here. See the API reference
documentation for the UI framework you're using.

A list-view control displays a collection of items, each consisting of
an icon and a label, and provides several ways to display and arrange
the items. For example, additional information about each item is
displayed in columns to the right of the icon and label. Windows
Explorer uses a list-view control to display files.

The window class name for a list-view control is WC_LISTVIEW, which is
defined as "SysListView" in Commctrl.h.

## IAccessible Methods

A list-view control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The list-view object itself does not have a **DefaultAction** property; however, the [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method double clicks list-view items. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

A list-view control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

- Microsoft Active Accessibility does not expose list-view item text in
  applications that use a callback function to add the text to the item.
- List-view items that are clipped do not have
  [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) set. To
  determine if a list item is clipped, clients can compare the item's
  coordinates returned by
  [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
  with the clipping region of the window.
- Microsoft Active Accessibility does not support using the
  [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
  method to navigate to the header control within a list-view control
  that is in Details view. However, clients use the
  [**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint)
  function to get to the header control.
- For non-rectangular objects such as list-view items in the Details
  view, the coordinates of the item's bounding rectangle retrieved by
  [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
  fail if tested with
  [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
  because **accHitTest** determines the object's boundaries on a
  pixel-by-pixel basis.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

