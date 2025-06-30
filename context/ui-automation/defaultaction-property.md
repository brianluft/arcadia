# DefaultAction Property

- 2019-08-23

Feedback

## In this article

An object's **DefaultAction** property describes the object's primary
method of manipulation from the user's viewpoint. An object's
**DefaultAction** property should be a verb or a short verb phrase.

The **DefaultAction** property is retrieved by calling
[**IAccessible::get_accDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdefaultaction).

To perform an object's default action, clients call
[**IAccessible::accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction).

Not all objects have default actions, and some objects have a default
action that is related to its [**Value**](value-property.md) property,
such as in the following examples:

- A selected check box has a default action of "Uncheck" and a value of
  "Checked."
- A cleared check box has a default action of "Check" and a value of
  "Unchecked."
- A button labeled "Print" has a default action of "Press," with no
  value.
- A static text control or an edit control that shows "Printer" has no
  default action, but has a value of "Printer."

 

 

------------------------------------------------------------------------

