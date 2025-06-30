# Slider Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Slider Control** objects for purposes of MSAA UI
Element Reference. How to create **Slider Control** objects in various
UI frameworks is not described here. See the API reference documentation
for the UI framework you're using.

 

A slider control, also called a trackbar control, lets a user select
from a range of values by moving a slider. The volume controls in the
Windows operating system are slider controls.

The window class name for a slider control is TRACKBAR_CLASS, which is
defined as "msctls_trackbar" in Commctrl.h.

The contents of the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties depend on whether the slider is vertical or horizontal and on
which of the following parts of the slider control is queried by the
client:

- Slider window
- Slider thumb
- Shaded area above (or to
- Shaded area below (or to the right of) the slider thumb

## IAccessible Methods

A slider control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

A slider control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

- [**get_accChild**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild)

- [**get_accChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount)

- [**get_accDescription**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdescription)

- [**get_accHelp**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelp)

- [**get_accHelpTopic**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelptopic)

- [**get_accKeyboardShortcut**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acckeyboardshortcut)—The
  **KeyboardShortcut** property is the slider window's access key, which
  is an underlined character in the text of the label for the slider.
  The returned string contains the access key character appended to the
  string "Alt+".

- [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname)—The
  **Name** property depends on the part of the slider that is queried.

  The parts of a vertical slider have the following names:

  | Slider part                    | Name                                |
  |--------------------------------|-------------------------------------|
  | Slider window                  | Static text control used as a label |
  | Slider thumb                   | "Position"                          |
  | Shaded area above slider thumb | "Page up"                           |
  | Shaded area below slider thumb | "Page down"                         |

   

  The parts of a horizontal slider have the following names:

  | Slider part | Name |
  |----|----|
  | Slider window | Static text control used as a label |
  | Slider thumb | "Position" |
  | Shaded area to the left of slider thumb | "Page left" |
  | Shaded area to the right of slider thumb | "Page right" |

   

- [**get_accParent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent)—The
  **Parent** property of the arrow buttons, scroll thumb, and the shaded
  area on either side of the thumb is the slider window. The **Parent**
  property of the slider window is a window (
  [**ROLE_SYSTEM_WINDOW**](object-roles.md) ) that surrounds the
  control and has the same **Name** property and window class name.

- [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole)—The
  **Role** property depends on the part of the slider that is queried.

  | Slider part | [Role](object-roles.md) |
  |----|----|
  | Slider window | [**ROLE_SYSTEM_SLIDER**](object-roles.md) |
  | Slider thumb | [**ROLE_SYSTEM_INDICATOR**](object-roles.md) |
  | Shaded areas on either side of the slider thumb | [**ROLE_SYSTEM_PUSHBUTTON**](object-roles.md) |

   

- [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate)—[Values](object-state-constants.md)
  for the **State** property depend on the part of the slider that is
  queried.

  | Slider Part | Possible state values |
  |----|----|
  | Slider window | [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) |
  | Slider thumb | Zero (0), which means the object is visible, or [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) |
  | Shaded areas on either side of the slider thumb | Zero (0), which means the object is visible, or [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) |

   

- [**get_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accvalue)—The
  **Value** property for the slider window indicates the position of the
  thumb and is a string that contains an integer from "0" through "100".

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

[**Scroll Bar**](scroll-bar.md)

 

 

------------------------------------------------------------------------

