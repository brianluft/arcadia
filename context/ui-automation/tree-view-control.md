# Tree View Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Tree View Control** objects for purposes of MSAA
UI Element Reference. How to create **Tree View Control** objects in
various UI frameworks is not described here. See the API reference
documentation for the UI framework you're using.

A tree view control displays a hierarchical list of items using lines to
connect related items in a hierarchy. Each item consists of a label and
an optional bitmap. Windows Explorer uses a tree view control to display
directories.

The window class name for a tree view control is WC_TREEVIEW, which is
defined as "SysTreeView" in Commctrl.h.

## IAccessible Methods

A tree view control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The tree view object itself does not have a [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method. Depending on the **State** property of an item in the tree view, **accDoDefaultAction** either expands or collapses the specified item. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

A tree view control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

The **accLocation** property of tree view items returns the location
only of the text in the item. The coordinates returned by
**accLocation** for tree view items do not include the icon located to
the left of the text.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

