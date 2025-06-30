# MDI Client Window (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

The multiple document interface (MDI) is a specification that defines
the standard user interface for applications written for Windows. An MDI
application enables a user to work with more than one document at a
time.

An MDI application has three kinds of windows: a frame window, a client
window, and a number of child windows. The frame window is like the main
window of an application, and it surrounds the client window. The client
window is a child of the frame window and serves as the background for
the child windows. The client window also provides support for creating
and manipulating the child windows in which documents are displayed.

The window class name for an MDI client window is "MDIClient".

## IAccessible Methods

An MDI client window supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

An MDI client window supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

