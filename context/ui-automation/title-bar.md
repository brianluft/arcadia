# Title Bar (MSAA UI Element Reference)

- 2022-04-02

Feedback

## In this article

Note

This topic describes **Title Bar** objects for purposes of MSAA UI
Element Reference. How to create **Title Bar** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

The title bar at the top of a window displays an application-defined
icon and line of text. The text specifies the name of the application
and indicates the purpose of the window. The title bar also makes it
possible for the user to move the window using a mouse or other pointing
device.

Title bars contain at least three small buttons that minimize, maximize
or restore, and close the window associated with the title bar. Title
bars also contain a context-sensitive Help button. Applications running
in the Far-East version of the Windows operating system may also contain
Input Method Editor (IME) buttons. Microsoft Active Accessibility
exposes these buttons as child elements of the title bar.

## IAccessible Methods

Title bars support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

Title bars support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

- Although an application's title bar has the **State** property flag
  [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md), it never
  has the **State** flag
  [**STATE_SYSTEM_FOCUSED**](object-state-constants.md). Setting focus
  to a title bar object focuses the application window.
- Because the title bar object does not support
  [**get_accChild**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild),
  the buttons on the title bar are simple elements. They do not support
  the
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
  interface themselves. The title bar object provides information about
  these child buttons.
- Because title bars do not get focus and have no default action, the
  [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction)
  and
  [**get_accDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdefaultaction)
  methods are not supported for this control.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

