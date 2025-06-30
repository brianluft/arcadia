# Hierarchical Navigation

- 2019-08-23

Feedback

## In this article

Often clients must move between objects based on their parent-child
relationships. For example, a client might already have information
about a toolbar control, but not have information about the buttons
contained within it.

The
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface exposes the hierarchical relationships between objects.
Clients can navigate from a parent object to its children or from a
child object to its parent by calling
[**IAccessible::get_accParent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent)
or
[**IAccessible::get_accChild**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild).

 

 

------------------------------------------------------------------------

