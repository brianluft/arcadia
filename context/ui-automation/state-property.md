# State Property

- 2019-08-23

Feedback

## In this article

The **State** property describes an object's status at a moment in time.
All objects support the **State** property.

The **State** property is retrieved by calling
[**IAccessible::get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate).

Microsoft Active Accessibility provides [object state
constants](object-state-constants.md), defined in oleacc.h, that are
combined to identify an object's state. It is recommended that server
developers use these predefined state values. If predefined state values
are returned, clients use
[**GetStateText**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-getstatetexta)
to retrieve a localized string that describes the state.

Graphics that are occasionally animated should have the **State**
property set to [**STATE_SYSTEM_ANIMATED**](object-state-constants.md)
and the [**Role**](role-property.md) property set to
[**ROLE_SYSTEM_GRAPHIC**](object-roles.md).

 

 

------------------------------------------------------------------------

