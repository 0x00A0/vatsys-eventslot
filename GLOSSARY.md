# vatSys Event Slot

A vatSys plugin that shows a controller which pilots booked a slot for an event, and which of them are online.

## Language

**Data source**:
A place bookings are read from, described by a link and by where the CID and the CTOT are found in the reply. A controller uses one at a time.
_Avoid_: provider, backend, API

**Event code**:
The text a data source uses to identify one event. The controller types it in.
_Avoid_: event ID, event name

**Booking**:
One pilot's reserved departure time in an event, identified by the pilot's CID.
_Avoid_: reservation, slot

**CTOT**:
The departure time of a booking, in UTC. It is the time the data source gives, never converted to an off-block time.
_Avoid_: slot time, COBT, ETD

**Online callsign**:
The callsign a booked pilot is connected to VATSIM with, or was last connected with since the event was loaded.
_Avoid_: booked callsign, flight number

**Slot list**:
The window that shows the online callsign and the CTOT of every booking whose pilot has been online since the event was loaded.
_Avoid_: booking list, event list

**CTOT window**:
The minutes around the CTOT, set by the controller, in which a flight is shown green.
_Avoid_: green period, tolerance

**Late**:
After the CTOT window, whether or not the flight has departed.
_Avoid_: expired, overdue
