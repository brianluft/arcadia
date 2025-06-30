# Screening Out Unnecessary Objects

- 2019-08-23

Feedback

## In this article

If you use [Inspect](inspect-objects.md) to examine a simple control
such as an OK push button in the Microsoft WordPad accessory, you can
see that these parent window objects also contain several invisible
child objects. These invisible objects have the same window class name
as the control and have the [State property](state-property.md) of
[**STATE_SYSTEM_INVISIBLE**](object-state-constants.md). The following
table lists the invisible child objects that Microsoft Active
Accessibility creates for the control.

| Name          | Role                                           | ChildCount |
|---------------|------------------------------------------------|------------|
| "System"      | [**ROLE_SYSTEM_MENUBAR**](object-roles.md)   | 0          |
| None          | [**ROLE_SYSTEM_TITLEBAR**](object-roles.md)  | 5          |
| "Application" | [**ROLE_SYSTEM_MENUBAR**](object-roles.md)   | 0          |
| "Vertical"    | [**ROLE_SYSTEM_SCROLLBAR**](object-roles.md) | 5          |
| "Horizontal"  | [**ROLE_SYSTEM_SCROLLBAR**](object-roles.md) | 5          |
| "Size Box"    | [**ROLE_SYSTEM_GRIP**](object-roles.md)      | 0          |

 

Client developers must identify and filter out these parent window
objects and invisible child objects because they do not provide
meaningful information to end users.

 

 

------------------------------------------------------------------------

