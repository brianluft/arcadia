# Up-Down Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Up-Down Control** objects for purposes of MSAA UI
Element Reference. How to create **Up-Down Control** objects in various
UI frameworks is not described here. See the API reference documentation
for the UI framework you're using.

An up-down control, also known as a spin control, combines a pair of
buttons displayed as arrows with a buddy edit control. Clicking the
arrows increments or decrements the value in the edit control.

The window class name for a up-down control is UPDOWN_CLASS, which is
defined as "msctls_updown32" in Commctrl.h.

## IAccessible Methods

An up-down control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

An up-down control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

Microsoft Active Accessibility exposes the buddy edit control as a
separate object.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

