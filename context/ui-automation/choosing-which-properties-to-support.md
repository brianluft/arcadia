# Choosing Which Properties to Support

- 2019-08-23

Feedback

## In this article

The
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties provide a way for server developers to describe a wide
variety of user interface elements. But not all of the properties are
applicable for every kind of user interface element. Additionally, some
properties provide descriptive information that is useful but not
essential.

Servers must support the following properties and methods for every
object:

- [**Name**](name-property.md)
- [**Role**](role-property.md)
- [**State**](state-property.md)
- [**Location**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
  and
  [**IAccessible::accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**Parent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent)
  and
  [**IAccessible::accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)

The following properties and method must be supported if they are
applicable to the object:

- [**KeyboardShortcut**](keyboardshortcut-property.md)
- [**Value**](value-property.md)

The following properties and method must be supported if the object has
children:

- [**Child**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild)
  and
  [**ChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount)
- [**Focus,
  Selection**](selection-and-focus-properties-and-methods.md), and
  [**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

The following properties are optional, but provide useful descriptive
information about the object. The
[**Description**](description-property.md) property is implemented to
describe bitmaps and other images.

- [**Description**](description-property.md)
- [**DefaultAction**](defaultaction-property.md) and
  [**IAccessible::accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction)
- [**Help**](help-property.md)
- [**HelpTopic**](helptopic-property.md)

 

 

------------------------------------------------------------------------

