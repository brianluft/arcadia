# Object State Constants

- 2025-01-10

Feedback

## In this article

This topic describes the constant values used to describe the state of
objects in an application UI. The state constants are defined in
oleacc.h.

An object is associated with one or more of these state values at any
time. The following object state constants are not used:
STATE_SYSTEM_ALERT_HIGH, STATE_SYSTEM_ALERT_MEDIUM,
STATE_SYSTEM_ALERT_LOW, and STATE_SYSTEM_FLOATING.

Clients retrieve an object's state by calling
[**IAccessible::get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate),
which returns an integer that is a combination of the following bit
flags. Clients call
[**GetStateText**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-getstatetexta)
with the state value to retrieve a localized string that describes the
object's state.

When the state of an object changes, servers should call
[**NotifyWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-notifywinevent)
with the [**EVENT_OBJECT_STATECHANGE**](event-constants.md) event
constant. However, objects with the STATE_SYSTEM_INVISIBLE,
STATE_SYSTEM_FOCUSED, and STATE_SYSTEM\_ SELECTED object state constants
have their own event constants. For these objects, do not use
**EVENT_OBJECT_STATECHANGE**. Instead, use the individual event
constant.

The following are object state constants:

[TABLE]

## Requirements

[TABLE]

------------------------------------------------------------------------

