# Desktop Window (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

The desktop window displays the desktop list view (which contains icons
such as My Computer) and the taskbar that contains the **Start** button.

This object is rarely queried by clients because the list view and the
taskbar cover the entire desktop. The desktop object is retrieved when
you log on, before the operating system shell displays the list view and
taskbar. In some cases, the desktop is obtained when navigating from
other objects.

The window class name for the desktop window is "#32769".

## IAccessible Methods

The desktop window supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

The desktop window supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

