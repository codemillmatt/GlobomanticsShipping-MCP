# Globomantics operations database

Owner: Globomantics IT, Data Platform team.
Applies to: the operations database used by Globomantics Shipping.

The operations database is a SQLite file. Globomantics Shipping reads its location from the setting `Operations:DatabasePath`.

The database holds the delivery providers we book with, their codes, every booked shipment, its tracking history, and the delivery problems that Operations reports.

## Conventions

- Every table is `STRICT`. SQLite rejects a value of the wrong type.
- Foreign keys are declared on every relationship. Turn on foreign keys for each connection.
- Times are UTC text in the format `yyyy-MM-ddTHH:mm:ss.fffZ`, for example `2026-01-31T14:05:00.000Z`. Text in this format sorts in time order.
- Weights are whole grams.
- Shipment references are `GBL-` followed by six digits. Comparisons on a shipment reference ignore case.
- Provider codes are stored exactly as the provider spells them.
- `PRAGMA user_version` gives the schema version. The current version is 1.

## Tables

| Table | Contents |
|---|---|
| `providers` | The delivery providers we book with. |
| `provider_services` | The services each provider offers. |
| `provider_status_mappings` | What each provider tracking code means in Globomantics Shipping statuses. |
| `shipments` | Every booked shipment. |
| `tracking_events` | Tracking updates exactly as the provider sent them. |
| `exception_playbooks` | Each type of delivery problem, with its priority and the recommended action from Operations. |
| `delivery_exceptions` | Delivery problems reported for a shipment. |

## Table: providers

One row for each delivery provider.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `provider_id` | TEXT | No | Primary key | Stable lowercase ID used in URLs and stored on shipments. |
| `display_name` | TEXT | No | | The provider name to show to users. |

A provider with no services or no status mappings is still in onboarding.
Users can book with a provider that has services, even if it has no status mappings.

## Table: provider_services

One row for each service that a provider offers.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `service_code` | TEXT | No | Primary key. Case-insensitive. | The provider's own service code. Service codes are unique across all providers. |
| `provider_id` | TEXT | No | Foreign key to `providers.provider_id` | The provider that offers the service. |
| `service_name` | TEXT | No | | The service name to show to users. |
| `service_level` | TEXT | No | | The Globomantics Shipping service level: `Economy`, `Standard`, `Express`, or `SameDay`. |
| `transit_days` | INTEGER | No | | The expected number of days in transit. Zero or more. |
| `sort_order` | INTEGER | No | | The order to show services for this provider. |

## Table: provider_status_mappings

One row for each tracking code that a provider sends.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `provider_id` | TEXT | No | Primary key, part 1. Foreign key to `providers.provider_id`. | The provider that sends the code. |
| `status_code` | TEXT | No | Primary key, part 2. Case-insensitive. | The provider's own tracking code. |
| `shipment_status` | TEXT | No | | The Globomantics Shipping status that the code means. |

The allowed statuses are `Booked`, `PickedUp`, `InTransit`, `OutForDelivery`, `Delivered`, `DeliveryFailed`, `OnHold`, and `Returned`.
A tracking code with no row in this table has the status Unknown.

## Table: shipments

One row for each booked shipment.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `shipment_reference` | TEXT | No | Primary key. Case-insensitive. | The shipment reference: `GBL-` and six digits. |
| `provider_id` | TEXT | No | Foreign key to `providers.provider_id` | The provider that carries the shipment. |
| `service_code` | TEXT | No | Foreign key to `provider_services.service_code` | The booked service. |
| `recipient_name` | TEXT | No | | The recipient's name. |
| `recipient_street` | TEXT | No | | The street address. |
| `recipient_postal_code` | TEXT | No | | The postal code. |
| `recipient_city` | TEXT | No | | The city. |
| `weight_grams` | INTEGER | No | | The parcel weight in grams. More than zero. |
| `booked_at_utc` | TEXT | No | | When the shipment was booked. |

## Table: tracking_events

One row for each tracking update from a provider.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `event_id` | INTEGER | No | Primary key | The event ID. |
| `shipment_reference` | TEXT | No | Foreign key to `shipments.shipment_reference` | The shipment that the update is for. |
| `occurred_at_utc` | TEXT | No | | When the event occurred, as the provider reported it. |
| `status_code` | TEXT | No | | The provider's tracking code, exactly as sent. |
| `location` | TEXT | No | | Where the event occurred. |

`status_code` has no foreign key. A provider can send a code that has no mapping yet.
The current status of a shipment comes from its latest event. A shipment with no events has the status Booked.

## Table: exception_playbooks

One row for each type of delivery problem. Operations owns this table.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `exception_code` | TEXT | No | Primary key | The problem type code. |
| `problem_label` | TEXT | No | | The problem title to show to users. |
| `recommended_action` | TEXT | No | | The recommended next action from Operations. |
| `priority` | INTEGER | No | | 1, 2, or 3. 1 is the most urgent. |

## Table: delivery_exceptions

One row for each delivery problem reported for a shipment.

| Column | Type | Null allowed | Key | Meaning |
|---|---|---|---|---|
| `exception_id` | INTEGER | No | Primary key | The problem ID. |
| `shipment_reference` | TEXT | No | Foreign key to `shipments.shipment_reference` | The shipment that has the problem. |
| `exception_code` | TEXT | No | Foreign key to `exception_playbooks.exception_code` | The problem type. |
| `details` | TEXT | No | | More information about this problem. |
| `reported_at_utc` | TEXT | No | | When the problem was reported. |
| `resolved_at_utc` | TEXT | Yes | | When the problem was resolved. Null means the problem is open. |

## Relationships

| From | To | Meaning |
|---|---|---|
| `provider_services.provider_id` | `providers.provider_id` | A provider offers many services. |
| `provider_status_mappings.provider_id` | `providers.provider_id` | A provider has many tracking codes. |
| `shipments.provider_id` | `providers.provider_id` | A provider carries many shipments. |
| `shipments.service_code` | `provider_services.service_code` | A shipment uses one service. |
| `tracking_events.shipment_reference` | `shipments.shipment_reference` | A shipment has many tracking events. |
| `delivery_exceptions.shipment_reference` | `shipments.shipment_reference` | A shipment can have many delivery problems. |
| `delivery_exceptions.exception_code` | `exception_playbooks.exception_code` | Each problem has one playbook. Join on this column to get the label, the recommended action, and the priority. |

## Indexes

| Index | Columns | Supports |
|---|---|---|
| `ix_provider_services_provider` | `provider_id`, `sort_order` | Services for one provider, in the order shown. |
| `ix_shipments_provider` | `provider_id` | Shipments for one provider. |
| `ix_tracking_events_shipment` | `shipment_reference`, `occurred_at_utc` | The tracking history of one shipment. |
| `ix_delivery_exceptions_shipment_resolution` | `shipment_reference`, `resolved_at_utc` | The open problems of one shipment. |

## Exact definitions

```sql
CREATE TABLE providers (
    provider_id TEXT NOT NULL PRIMARY KEY,
    display_name TEXT NOT NULL
) STRICT;

CREATE TABLE provider_services (
    service_code TEXT NOT NULL PRIMARY KEY COLLATE NOCASE,
    provider_id TEXT NOT NULL REFERENCES providers(provider_id),
    service_name TEXT NOT NULL,
    service_level TEXT NOT NULL CHECK (
        service_level IN ('Economy', 'Standard', 'Express', 'SameDay')
    ),
    transit_days INTEGER NOT NULL CHECK (transit_days >= 0),
    sort_order INTEGER NOT NULL
) STRICT;

CREATE TABLE provider_status_mappings (
    provider_id TEXT NOT NULL REFERENCES providers(provider_id),
    status_code TEXT NOT NULL COLLATE NOCASE,
    shipment_status TEXT NOT NULL CHECK (
        shipment_status IN (
            'Booked', 'PickedUp', 'InTransit', 'OutForDelivery',
            'Delivered', 'DeliveryFailed', 'OnHold', 'Returned'
        )
    ),
    PRIMARY KEY (provider_id, status_code)
) STRICT;

CREATE TABLE shipments (
    shipment_reference TEXT NOT NULL PRIMARY KEY COLLATE NOCASE CHECK (
        shipment_reference GLOB 'GBL-[0-9][0-9][0-9][0-9][0-9][0-9]'
    ),
    provider_id TEXT NOT NULL REFERENCES providers(provider_id),
    service_code TEXT NOT NULL REFERENCES provider_services(service_code),
    recipient_name TEXT NOT NULL,
    recipient_street TEXT NOT NULL,
    recipient_postal_code TEXT NOT NULL,
    recipient_city TEXT NOT NULL,
    weight_grams INTEGER NOT NULL CHECK (weight_grams > 0),
    booked_at_utc TEXT NOT NULL
) STRICT;

CREATE TABLE tracking_events (
    event_id INTEGER NOT NULL PRIMARY KEY,
    shipment_reference TEXT NOT NULL REFERENCES shipments(shipment_reference),
    occurred_at_utc TEXT NOT NULL,
    status_code TEXT NOT NULL,
    location TEXT NOT NULL
) STRICT;

CREATE TABLE exception_playbooks (
    exception_code TEXT NOT NULL PRIMARY KEY,
    problem_label TEXT NOT NULL,
    recommended_action TEXT NOT NULL,
    priority INTEGER NOT NULL CHECK (priority BETWEEN 1 AND 3)
) STRICT;

CREATE TABLE delivery_exceptions (
    exception_id INTEGER NOT NULL PRIMARY KEY,
    shipment_reference TEXT NOT NULL REFERENCES shipments(shipment_reference),
    exception_code TEXT NOT NULL REFERENCES exception_playbooks(exception_code),
    details TEXT NOT NULL,
    reported_at_utc TEXT NOT NULL,
    resolved_at_utc TEXT,
    CHECK (resolved_at_utc IS NULL OR resolved_at_utc >= reported_at_utc)
) STRICT;

CREATE INDEX ix_provider_services_provider
    ON provider_services (provider_id, sort_order);

CREATE INDEX ix_shipments_provider
    ON shipments (provider_id);

CREATE INDEX ix_tracking_events_shipment
    ON tracking_events (shipment_reference, occurred_at_utc);

CREATE INDEX ix_delivery_exceptions_shipment_resolution
    ON delivery_exceptions (shipment_reference, resolved_at_utc);
```
