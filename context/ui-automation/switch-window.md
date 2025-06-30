# Switch Window (MSAA UI Element Reference)

- 2021-06-03

Feedback

## In this article

The switch window displays whenever a user presses ALT+TAB to switch to
a different application. The switch window contains an icon for each
application currently running.

The window class name for the switch window is "#32771".

## IAccessible Methods

The switch window supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The switch window object itself does not have a **DefaultAction** property. The [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method for each item in the switch window activates the specified item. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

 

## IAccessible Properties

The switch window supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

| Property | Description |
|----|----|
| [**get_accChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount) | The **ChildCount** property is zero. |
| [**get_accDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdefaultaction) | The switch window object itself does not have a **DefaultAction** property. The **DefaultAction** property for each item in the switch window is "Switch". |
| [**get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus) | The switch window parent object cannot receive focus; only the individual children can receive focus. |
| [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname) | The switch window object itself does not have a **Name** property. The **Name** property for each application icon in the switch window is the same as the displayed application name. |
| [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole) | The switch window object itself has a **Role** property of "window \[32771\]". Also, each application icon in the switch window has the **Role** property [**ROLE_SYSTEM_LISTITEM**](object-roles.md). |
| [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate) | The switch window object itself does not support the **State** property. The **State** value for the list view items is [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md). |

 

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

 

 

------------------------------------------------------------------------

