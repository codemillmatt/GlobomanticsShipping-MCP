# Globomantics Shipping business rules

Owner: Globomantics Operations, Business Analysis.
Applies to: the Globomantics Shipping application.

This document states how Globomantics Shipping must behave for customers and for Operations staff.
It does not say how to build a feature.
If a requirement here conflicts with a technical convention, ask Business Analysis before you continue.

Each rule has an ID. Quote the ID in questions, tests, and pull requests.

## Status of each area

| Area | Status |
|---|---|
| Shipment references | Live |
| Booking | Live |
| Delivery providers | Live |
| Tracking statuses | Live |
| Shipment list | Live |
| Delivery exceptions | Approved for development |
| Cancellation | Planned. Do not build. |

## Terms

| Term | Meaning |
|---|---|
| Shipment | One parcel that we booked with one delivery provider. |
| Provider | A delivery company that carries our parcels. |
| Service | A delivery option that a provider sells, for example next-day delivery. |
| Tracking update | A message from a provider about where a parcel is. |
| Delivery problem | An issue that Operations reports for a shipment, for example a failed delivery attempt. |
| Open problem | A delivery problem that Operations has not resolved. |
| Playbook | The Operations instructions for one type of delivery problem: its title, its urgency, and its recommended action. |

## Shipment references

- **REF-1.** Every shipment has a reference in the format `GBL-` followed by six digits.
- **REF-2.** We give each new shipment the next number after the highest reference in use. We never reuse a reference.
- **REF-3.** A search for a reference ignores upper and lower case.
- **REF-4.** Show references in upper case everywhere: on screens, in links, and in messages.

## Booking

- **BOOK-1.** A booking needs the recipient's name, street address, postal code, and city. All four are mandatory.
- **BOOK-2.** The parcel weight must be from 0.1 kg to 30 kg.
- **BOOK-3.** The user selects one service from one provider. Only providers that offer services appear in the list.
- **BOOK-4.** A new shipment starts with the status Booked.
- **BOOK-5.** After a successful booking, show the new shipment and a confirmation that names its reference and provider.
- **BOOK-6.** A booking stays in the system. It does not disappear when the application restarts.

## Delivery providers

- **PROV-1.** Each provider has its own service names and tracking codes. We keep them exactly as the provider sends them.
- **PROV-2.** A provider is in onboarding until we know both its services and its tracking codes. Users can book with a provider that offers services, even if its tracking codes are not yet known.
- **PROV-3.** The Providers page shows every provider, its services, and the meaning of each of its tracking codes.
- **PROV-4.** The Providers page lists any tracking code that we received from a provider but cannot translate. Operations uses this list to request new translations.

## Tracking statuses

- **TRACK-1.** We translate every provider tracking code into one of our own statuses. Our statuses are Booked, Picked up, In transit, Out for delivery, Delivered, Delivery failed, On hold, and Returned to sender.
- **TRACK-2.** A tracking code that we cannot translate has the status Unknown. Never guess a status for it.
- **TRACK-3.** The current status of a shipment comes from its most recent tracking update. A shipment with no tracking updates is Booked.
- **TRACK-4.** The shipment page shows every tracking update, newest first, with our status next to each one.

## Shipment list

- **LIST-1.** The shipment list has four views: All, In progress, Needs attention, and Delivered.
- **LIST-2.** Needs attention shows shipments with the status Delivery failed, On hold, Returned to sender, or Unknown.
- **LIST-3.** In progress shows shipments that are not delivered and do not need attention.
- **LIST-4.** Users can also filter the list by provider. The view and the provider filter stay selected when the user opens a shipment and goes back.
- **LIST-5.** The list shows the most recent activity first.

## Delivery exceptions

Operations staff need to see open delivery problems on the shipment page, so that they can act on them without a separate system.

- **EXC-1.** The shipment page shows a Delivery exceptions panel.
- **EXC-2.** The panel shows only the open problems for that shipment. It never shows resolved problems.
- **EXC-3.** A problem is open until Operations records that it is resolved. Do not decide that a problem is resolved from its age or from the shipment's tracking status.
- **EXC-4.** For each problem, show the problem title and the details from the report.
- **EXC-5.** For each problem, show the recommended action from the Operations playbook for that problem type. Never write, change, or generate a recommended action.
- **EXC-6.** Show the most urgent problems first. Operations sets the urgency of each problem type in its playbook. When two problems have the same urgency, show the most recently reported problem first.
- **EXC-7.** When a shipment has no open problems, show the message "No unresolved delivery problems."
- **EXC-8.** A new booking has no problems and shows the message from EXC-7.
- **EXC-9.** If the problem information is not available, tell the user that it is not available. Do not show the message from EXC-7 in this case, because that message would be false.
- **EXC-10.** The panel only shows information. Users cannot resolve, edit, or delete a problem from the panel.
- **EXC-11.** The panel must not change how booking, tracking, or the shipment list behave.

## Cancellation

Status: Planned. Do not build. Business Analysis will confirm the rules below before development starts.

- **CAN-1.** A user can cancel a shipment only while its status is Booked. After the provider collects the parcel, cancellation is not possible.
- **CAN-2.** A cancelled shipment keeps its reference. We do not reuse the reference.
- **CAN-3.** The user must confirm a cancellation before it takes effect.
- **CAN-4.** A cancelled shipment stays visible, with a clear Cancelled label.
