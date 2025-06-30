# SELFLAG Constants

- 2022-04-02

Feedback

## In this article

This topic describes the constant values used to specify how an
accessible object becomes selected or takes the focus. The constants are
defined in oleacc.h and are used with the
[**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
method.

The following combinations are not allowed:

- SELFLAG_ADDSELECTION \| SELFLAG_REMOVESELECTION
- SELFLAG_ADDSELECTION \| SELFLAG_TAKESELECTION
- SELFLAG_REMOVESELECTION \| SELFLAG_TAKESELECTION
- SELFLAG_EXTENDSELECTION \| SELFLAG_TAKESELECTION

**Note to clients :** Microsoft Active Accessibility does not support
the selection of the text contained in edit and rich edit controls
because the text is exposed as a string in the object's [Value
property](value-property.md).

For information on how to perform complex selection operations, see
[Selecting Child Objects](selecting-child-objects.md).

[TABLE]

## Requirements

[TABLE]

## See also

[**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

[Selecting Child Objects](selecting-child-objects.md)

------------------------------------------------------------------------

