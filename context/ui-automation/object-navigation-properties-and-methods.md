# Object Navigation Properties and Methods

- 2019-08-23

Feedback

## In this article

Clients *navigate* from one object to another using methods such as
[**IAccessible::accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
and
[**IAccessible::accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest).
These methods allow clients to retrieve either a child ID or the address
of another object's
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface. Navigation allows clients to explore how objects are related
to each other. Note that navigating to another object does not change
the selection or focus.

The
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface provides properties and methods that support the following
kinds of navigation:

- [Hierarchical Navigation](hierarchical-navigation.md)
- [Spatial and Logical Navigation](spatial-and-logical-navigation.md)
- [Navigation Through Hit Testing and Screen
  Location](navigation-through-hit-testing-and-screen-location.md)

 

 

------------------------------------------------------------------------

