# Setting Properties for Animated or Moving Objects

- 2019-08-23

Feedback

## In this article

For animation controls, such as the animation control displayed when
copying files, use the [**ROLE_SYSTEM_ANIMATION**](object-roles.md)
object role. For graphics that are occasionally animated, use the
[**ROLE_SYSTEM_GRAPHIC**](object-roles.md) object role with the
[**State**](state-property.md) set to
[**STATE_SYSTEM_ANIMATED**](object-state-constants.md).

Use the [**STATE_SYSTEM_ANIMATED**](object-state-constants.md) flag to
mark an object whose appearance changes rapidly. Clients use this flag
to avoid notifying users repeatedly for what is really a single series
of visual changes.

An example of this is marquee text, which is disclosed progressively as
it scrolls across the screen. Such objects are given the attribute of
[**STATE_SYSTEM_ANIMATED**](object-state-constants.md). In most cases
the object's [**Value**](value-property.md) string reflects the entire
text, even the portion not currently visible. Changing the **Value**
string frequently to correspond to the text currently visible is not
recommended because it results in far too many
[**EVENT_OBJECT_VALUECHANGE**](event-constants.md) events that do not
convey useful information.

For example, in a window that contains a rectangular region that shows
the word "Yes!" moving in a figure-eight pattern, the
[**Role**](role-property.md) is
[**ROLE_SYSTEM_GRAPHIC**](object-roles.md), the
[**Value**](value-property.md) property is the string displayed, the
[**Location**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
property is the bounding rectangle around the text, and the
[**STATE_SYSTEM_ANIMATED**](object-state-constants.md) attribute flag
is set. The [**Description**](description-property.md) is "The word
'Yes!' is moving around the screen in a figure-eight pattern." The
server generates only
[**EVENT_OBJECT_STATECHANGE**](event-constants.md) events when the
object starts or ceases animation.

 

 

------------------------------------------------------------------------

