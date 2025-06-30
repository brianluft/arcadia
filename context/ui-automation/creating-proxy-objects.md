# Creating Proxy Objects

- 2019-08-23

Feedback

## In this article

In addition to designing classes that implement
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties and methods, server developers may also need to design
*proxy* objects that monitor the life span of accessible objects. If an
accessible object in an application is available the entire time the
application is running, then you do not need to create a proxy object.
If it is possible to destroy the accessible object while the application
is running, then you must create a proxy object.

## In this section

- [What Are Proxy Objects?](what-are-proxy-objects.md)
- [Why Proxy Objects Are Needed](why-proxy-objects-are-needed.md)
- [Design Considerations for Proxy
  Objects](design-considerations-for-proxy-objects.md)

 

 

------------------------------------------------------------------------

