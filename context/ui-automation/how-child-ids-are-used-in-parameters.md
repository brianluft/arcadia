# How Child IDs Are Used in Parameters

- 2020-08-19

Feedback

## In this article

This topic describes input parameters, output parameters, and special
cases for interpreting child IDs returned from
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods.

## Input Parameters

Many of the Microsoft Active Accessibility functions and most of the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties take a
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)
structure as an input parameter. For most of the **IAccessible**
properties, this parameter allows client developers to specify whether
they want information about the object itself or about one of the
object's simple elements.

Microsoft Active Accessibility provides the constant **CHILDID_SELF** to
indicate that information is needed about the object itself. To obtain
information about a simple element, client developers specify its child
ID in the
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)
parameter.

When initializing a
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)
parameter, be sure to specify **VT_I4** in the **vt** member in addition
to specifying the child ID value (or **CHILDID_SELF**) in the **lVal**
member.

For example, to get the name of an object, and not one of the object's
child elements, initialize the
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)
for the first parameter of
[**IAccessible::get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname)
( **CHILDID_SELF** in the **lVal** member and **VT_I4** in the **vt**
member), and then call **IAccessible::get_accName**.

## Output Parameters

Several
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
functions and methods have a
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)\*
output parameter that contains a child ID or an
[**IDispatch**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oaidl/nn-oaidl-idispatch)
interface pointer to a child object. There are different steps that a
client must take depending on whether they receive a **VT_I4** child ID
(simple element) or an **IDispatch** interface pointer with
**CHILDID_SELF** (full object). Following these steps will provide an
**IAccessible** interface pointer and child ID that together allow
clients to use the **IAccessible** methods and properties. These steps
apply to the
[**IAccessible::accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest),
[**get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus),
and
[**get_accSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accselection)
methods. They also apply to the
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent),
[**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint),
and
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow)
client functions.

The following table lists the possible result returned and the required
post-processing steps so that clients will have an
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointer and child ID.

[TABLE]

Before you can use a
[**VARIANT**](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/ns-oaidl-variant)
parameter, you must initialize it by calling the
[**VariantInit**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-variantinit)
Component Object Model (COM) function. When finished with the structure,
call
[**VariantClear**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-variantclear)
to free the memory reserved for that **VARIANT**.

## Special Cases

There are exceptions to the guidelines in the above table, such as when
a child ID is returned by the
[**IAccessible::accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
method. Servers must return an
[**IDispatch**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oaidl/nn-oaidl-idispatch)
interface if the child is an accessible object. If a child ID is
returned by **IAccessible::accHitTest**, the child is a simple element.

In addition, there are special cases for
[**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate).
For more information, see **IAccessible::accNavigate** and [Spatial and
Logical Navigation](spatial-and-logical-navigation.md).

## Related topics

**Conceptual**

[IDispatch Interface](idispatch-interface.md)

[VARIANT Structure](variant-structure.md)

------------------------------------------------------------------------

