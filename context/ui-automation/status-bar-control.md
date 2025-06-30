# Status Bar Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Status Bar Control** objects for purposes of MSAA
UI Element Reference. How to create **Status Bar Control** objects in
various UI frameworks is not described here. See the API reference
documentation for the UI framework you're using.

Status bars display status information in a horizontal window at the
bottom of an application window. Status bars are often divided into
parts, called panes, and each pane displays different status
information. Additionally, status bars can contain objects of different
types, including buttons and progress bars. The window class name for a
status bar control is STATUSCLASSNAME, which is defined as
"msctls_statusbar32" in Commctrl.h.

## IAccessible Methods

Status bars support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

Status bars support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

Because keyboard shortcuts are not supported for status bar controls or
text areas on status bars,
[**get_accKeyboardShortcut**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acckeyboardshortcut)
is not supported.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

