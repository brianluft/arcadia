# Object Roles

- 2022-06-21

Feedback

## In this article

This topic describes the constant values used to describe the roles of
various UI objects in an application. The role constants are defined in
the Oleacc.h file.

You should use only role constants listed here; do not add custom roles
or roles that are not predefined.

Before using these object roles, developers of client applications must
use the [Inspect](inspect-objects.md) tool to verify that object roles
are being used by UI elements.

To retrieve the role of an object, clients call the
[**IAccessible::get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole)
method, which must return one of the values described in the table. To
retrieve a localized string that describes the object's role, clients
call the
[**GetRoleText**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-getroletexta)
function with the role value. The localized strings for the role values
are in the oleaccrc.dll file.

[TABLE]

## Requirements

[TABLE]

------------------------------------------------------------------------

