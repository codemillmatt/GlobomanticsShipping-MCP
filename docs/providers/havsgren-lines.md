# Havsgren Lines integration spec

This is the provider catalog entry for Havsgren Lines. Copy codes exactly as written here.

It covers the codes Havsgren Lines sent during the pilot.

## Services

| Code | Name | Globomantics Shipping level | Transit days |
| --- | --- | --- | --- |
| `FJF-ECO` | Havsgren Economy | Economy | 5 |
| `FJF-STD` | Havsgren Standard | Standard | 3 |
| `FJF-NXT` | Havsgren Next Day | Express | 1 |

## Tracking codes

| Code | Meaning | Globomantics Shipping status |
| --- | --- | --- |
| `MANIFESTED` | Shipment details received | Booked |
| `COLLECTED` | Collected from the sender | Picked up |
| `AT_HUB` | Arrived at a Havsgren Lines terminal | In transit |
| `IN_LINEHAUL` | Moving between terminals | In transit |
| `WITH_COURIER` | With the courier for delivery | Out for delivery |
| `DELIVERED_NEIGHBOUR` | Delivered to a neighbour | Delivered |
| `ATTEMPT_FAILED` | Delivery attempt failed | Delivery failed |
| `IN_LOCKER` | Waiting in a parcel locker for collection | On hold |
| `ADDRESS_QUERY` | Held while the address is checked | On hold |

Tracking codes are matched without regard to case. Any other code shows as Unknown in Globomantics Shipping.
