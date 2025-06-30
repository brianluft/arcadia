# Interaction with WinEvents

- 2020-01-24

Feedback

## In this article

The Dynamic Annotation run time will not send
[WinEvents](winevents-infrastructure.md); it is the annotator's
responsibility to send appropriate events, when necessary. If you need
to send WinEvents, be sure to send them after the annotation has taken
place.

For example, if you use
[**IAccPropServices::SetPropValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-setpropvalue)
to set the [**Name**](name-property.md) property of an element, send
an [**EVENT_OBJECT_NAMECHANGE**](event-constants.md) event for that
object after **SetPropValue** returns.

However, if you use
[**IAccPropServices::SetPropValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-setpropvalue)
to set the ValueMap for a slider, no events are required because setting
the ValueMap does not change the slider's value.

 

 

------------------------------------------------------------------------

