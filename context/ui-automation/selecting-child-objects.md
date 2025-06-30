# Selecting Child Objects

- 2019-08-23

Feedback

## In this article

Clients call the
[**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
method to modify selection or keyboard focus among the children in an
object. The [SELFLAG Constants](selflag.md) specified with the call
define the operation to perform.

If
[**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
is called with the [**SELFLAG_TAKEFOCUS**](selflag.md) flag on a child
object that has an **HWND**, the flag takes effect only if the object's
parent has the focus.

## Performing Complex Selection Operations

The following describes which SELFLAG values to specify when calling
[**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
to perform complex selection operations.

**To simulate a click**

- [**SELFLAG_TAKEFOCUS**](selflag.md) \|
  [**SELFLAG_TAKESELECTION**](selflag.md)

**To select a target item by simulating CTRL + click**

- [**SELFLAG_TAKEFOCUS**](selflag.md) \|
  [**SELFLAG_ADDSELECTION**](selflag.md)

**To cancel selection of a target item by simulating CTRL + click**

- [**SELFLAG_TAKEFOCUS**](selflag.md) \|
  [**SELFLAG_REMOVESELECTION**](selflag.md)

**To simulate SHIFT + click**

- [**SELFLAG_TAKEFOCUS**](selflag.md) \|
  [**SELFLAG_EXTENDSELECTION**](selflag.md)

**To select a range of objects and put focus on the last object**

1.  Specify [**SELFLAG_TAKEFOCUS**](selflag.md) on the starting object
    to set the selection anchor.
2.  Call
    [**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
    again and specify [**SELFLAG_EXTENDSELECTION**](selflag.md) \|
    [**SELFLAG_TAKEFOCUS**](selflag.md) on the last object.

**To deselect all objects**

1.  Specify [**SELFLAG_TAKESELECTION**](selflag.md) on any object.
    This flag deselects all selected objects except the one just
    selected.
2.  Call
    [**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
    again and specify [**SELFLAG_REMOVESELECTION**](selflag.md) on the
    remaining object.

 

 

------------------------------------------------------------------------

