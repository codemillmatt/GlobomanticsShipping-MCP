PRAGMA user_version = 1;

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
