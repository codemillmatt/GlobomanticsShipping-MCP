-- Reference data and the current shipment book.
-- $now is the UTC time when the database is created. Event times are relative to it.

INSERT INTO providers (provider_id, display_name)
VALUES
    ('harbor-post', 'Harbor Post'),
    ('swiftline', 'Greyvall Couriers'),
    ('havsgren-lines', 'Havsgren Lines');

INSERT INTO provider_services (service_code, provider_id, service_name, service_level, transit_days, sort_order)
VALUES
    ('HP-ECO', 'harbor-post', 'Harbor Economy', 'Economy', 4, 1),
    ('HP-PRI', 'harbor-post', 'Harbor Priority', 'Standard', 2, 2),
    ('HP-EXP', 'harbor-post', 'Harbor Express', 'Express', 1, 3),
    ('GC-2H', 'swiftline', 'Two-hour courier', 'SameDay', 0, 1),
    ('GC-SD', 'swiftline', 'Same-day courier', 'SameDay', 0, 2),
    ('GC-ND', 'swiftline', 'Next-day courier', 'Express', 1, 3),
    ('HL-ECO', 'havsgren-lines', 'Havsgren Economy', 'Economy', 5, 1),
    ('HL-STD', 'havsgren-lines', 'Havsgren Standard', 'Standard', 3, 2),
    ('HL-NXT', 'havsgren-lines', 'Havsgren Next Day', 'Express', 1, 3);

INSERT INTO provider_status_mappings (provider_id, status_code, shipment_status)
VALUES
    ('harbor-post', 'PRE_ADVICE', 'Booked'),
    ('harbor-post', 'ACCEPTED', 'PickedUp'),
    ('harbor-post', 'IN_TRANSIT', 'InTransit'),
    ('harbor-post', 'ARRIVED_AT_DEPOT', 'InTransit'),
    ('harbor-post', 'OUT_FOR_DELIVERY', 'OutForDelivery'),
    ('harbor-post', 'DELIVERED', 'Delivered'),
    ('harbor-post', 'DELIVERED_TO_PICKUP_POINT', 'Delivered'),
    ('harbor-post', 'NOT_DELIVERED', 'DeliveryFailed'),
    ('harbor-post', 'HELD', 'OnHold'),
    ('harbor-post', 'RETURNED', 'Returned'),
    ('swiftline', 'CRT', 'Booked'),
    ('swiftline', 'PKU', 'PickedUp'),
    ('swiftline', 'ENR', 'InTransit'),
    ('swiftline', 'OFD', 'OutForDelivery'),
    ('swiftline', 'DLV', 'Delivered'),
    ('swiftline', 'ATT', 'DeliveryFailed'),
    ('swiftline', 'HLD', 'OnHold'),
    ('swiftline', 'RTS', 'Returned'),
    ('havsgren-lines', 'MANIFESTED', 'Booked'),
    ('havsgren-lines', 'COLLECTED', 'PickedUp'),
    ('havsgren-lines', 'AT_HUB', 'InTransit'),
    ('havsgren-lines', 'IN_LINEHAUL', 'InTransit'),
    ('havsgren-lines', 'WITH_COURIER', 'OutForDelivery'),
    ('havsgren-lines', 'DELIVERED_NEIGHBOUR', 'Delivered'),
    ('havsgren-lines', 'ATTEMPT_FAILED', 'DeliveryFailed'),
    ('havsgren-lines', 'IN_LOCKER', 'OnHold'),
    ('havsgren-lines', 'ADDRESS_QUERY', 'OnHold');

INSERT INTO shipments
    (shipment_reference, provider_id, service_code, recipient_name, recipient_street,
     recipient_postal_code, recipient_city, weight_grams, booked_at_utc)
VALUES
    ('GBL-104201', 'harbor-post', 'HP-ECO', 'John Doe', 'Example Street 1', '000 00', 'Linköping', 2400, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-98 hours')),
    ('GBL-104202', 'harbor-post', 'HP-PRI', 'Jane Smith', 'Example Street 2', '000 00', 'Uppsala', 1100, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-50 hours')),
    ('GBL-104203', 'harbor-post', 'HP-ECO', 'Michael Johnson', 'Example Street 3', '000 00', 'Malmö', 5600, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-120 hours')),
    ('GBL-104204', 'harbor-post', 'HP-PRI', 'Emily Williams', 'Example Street 4', '000 00', 'Sundsvall', 3000, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-75 hours')),
    ('GBL-104205', 'swiftline', 'GC-2H', 'James Brown', 'Example Street 5', '000 00', 'Gothenburg', 1200, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-3 hours')),
    ('GBL-104206', 'swiftline', 'GC-SD', 'Emma Taylor', 'Example Street 6', '000 00', 'Gothenburg', 4200, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-6 hours')),
    ('GBL-104207', 'swiftline', 'GC-SD', 'William Clark', 'Example Street 7', '000 00', 'Gothenburg', 900, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-30 hours')),
    ('GBL-104208', 'havsgren-lines', 'HL-STD', 'Olivia Miller', 'Example Street 8', '000 00', 'Stockholm', 1800, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-52 hours')),
    ('GBL-104209', 'havsgren-lines', 'HL-NXT', 'Liam Anderson', 'Example Street 9', '000 00', 'Stockholm', 700, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-30 hours')),
    ('GBL-104210', 'havsgren-lines', 'HL-ECO', 'Sophia Lewis', 'Example Street 10', '000 00', 'Uppsala', 6500, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-70 hours')),
    ('GBL-104211', 'havsgren-lines', 'HL-STD', 'Benjamin Thomas', 'Example Street 11', '000 00', 'Malmö', 2200, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-20 hours')),
    ('GBL-104212', 'harbor-post', 'HP-ECO', 'Lucas Martin', 'Example Street 12', '000 00', 'Uppsala', 1400, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-2 hours')),
    ('GBL-104213', 'harbor-post', 'HP-PRI', 'Grace Lee', 'Example Street 13', '000 00', 'Malmö', 2100, strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4 hours'));

INSERT INTO tracking_events (event_id, shipment_reference, occurred_at_utc, status_code, location)
VALUES
    (1, 'GBL-104201', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-98 hours'), 'PRE_ADVICE', 'Gothenburg'),
    (2, 'GBL-104201', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-90 hours'), 'ACCEPTED', 'Gothenburg terminal'),
    (3, 'GBL-104201', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-70 hours'), 'IN_TRANSIT', 'Jönköping depot'),
    (4, 'GBL-104201', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-30 hours'), 'ARRIVED_AT_DEPOT', 'Linköping depot'),
    (5, 'GBL-104201', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-8 hours'), 'OUT_FOR_DELIVERY', 'Linköping'),
    (6, 'GBL-104201', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4 hours'), 'DELIVERED', 'Linköping'),
    (7, 'GBL-104202', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-50 hours'), 'PRE_ADVICE', 'Gothenburg'),
    (8, 'GBL-104202', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-44 hours'), 'ACCEPTED', 'Gothenburg terminal'),
    (9, 'GBL-104202', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-20 hours'), 'IN_TRANSIT', 'Örebro depot'),
    (10, 'GBL-104203', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-120 hours'), 'PRE_ADVICE', 'Gothenburg'),
    (11, 'GBL-104203', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-110 hours'), 'ACCEPTED', 'Gothenburg terminal'),
    (12, 'GBL-104203', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-96 hours'), 'IN_TRANSIT', 'Halmstad depot'),
    (13, 'GBL-104203', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-50 hours'), 'ARRIVED_AT_DEPOT', 'Malmö depot'),
    (14, 'GBL-104203', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-27 hours'), 'OUT_FOR_DELIVERY', 'Malmö'),
    (15, 'GBL-104203', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-22 hours'), 'NOT_DELIVERED', 'Malmö'),
    (16, 'GBL-104204', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-75 hours'), 'PRE_ADVICE', 'Gothenburg'),
    (17, 'GBL-104204', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-70 hours'), 'ACCEPTED', 'Gothenburg terminal'),
    (18, 'GBL-104204', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-52 hours'), 'IN_TRANSIT', 'Gävle depot'),
    (19, 'GBL-104204', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-40 hours'), 'HELD', 'Sundsvall depot'),
    (20, 'GBL-104205', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-3 hours'), 'CRT', 'Gothenburg'),
    (21, 'GBL-104205', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-2.6 hours'), 'PKU', 'Gothenburg warehouse'),
    (22, 'GBL-104205', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-2.2 hours'), 'ENR', 'Gothenburg'),
    (23, 'GBL-104205', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-1.6 hours'), 'OFD', 'Gothenburg'),
    (24, 'GBL-104205', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-1.1 hours'), 'DLV', 'Gothenburg'),
    (25, 'GBL-104206', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-6 hours'), 'CRT', 'Gothenburg'),
    (26, 'GBL-104206', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-5 hours'), 'PKU', 'Gothenburg warehouse'),
    (27, 'GBL-104206', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4.5 hours'), 'ENR', 'Gothenburg'),
    (28, 'GBL-104206', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-0.5 hours'), 'OFD', 'Gothenburg'),
    (29, 'GBL-104207', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-30 hours'), 'CRT', 'Gothenburg'),
    (30, 'GBL-104207', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-29 hours'), 'PKU', 'Gothenburg warehouse'),
    (31, 'GBL-104207', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-27 hours'), 'OFD', 'Gothenburg'),
    (32, 'GBL-104207', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-26 hours'), 'ATT', 'Gothenburg'),
    (33, 'GBL-104207', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-6 hours'), 'RTS', 'Gothenburg warehouse'),
    (34, 'GBL-104208', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-52 hours'), 'MANIFESTED', 'Gothenburg'),
    (35, 'GBL-104208', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-47 hours'), 'COLLECTED', 'Gothenburg warehouse'),
    (36, 'GBL-104208', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-40 hours'), 'AT_HUB', 'Havsgren Lines terminal Jönköping'),
    (37, 'GBL-104208', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-30 hours'), 'IN_LINEHAUL', 'Jönköping to Stockholm'),
    (38, 'GBL-104208', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-14 hours'), 'AT_HUB', 'Havsgren Lines terminal Stockholm'),
    (39, 'GBL-104208', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-3 hours'), 'WITH_COURIER', 'Stockholm'),
    (40, 'GBL-104209', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-30 hours'), 'MANIFESTED', 'Gothenburg'),
    (41, 'GBL-104209', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-26 hours'), 'COLLECTED', 'Gothenburg warehouse'),
    (42, 'GBL-104209', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-20 hours'), 'AT_HUB', 'Havsgren Lines terminal Stockholm'),
    (43, 'GBL-104209', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-8 hours'), 'WITH_COURIER', 'Stockholm'),
    (44, 'GBL-104209', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-6 hours'), 'DELIVERED_NEIGHBOUR', 'Stockholm'),
    (45, 'GBL-104210', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-70 hours'), 'MANIFESTED', 'Gothenburg'),
    (46, 'GBL-104210', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-66 hours'), 'COLLECTED', 'Gothenburg warehouse'),
    (47, 'GBL-104210', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-60 hours'), 'AT_HUB', 'Havsgren Lines terminal Jönköping'),
    (48, 'GBL-104210', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-26 hours'), 'WITH_COURIER', 'Uppsala'),
    (49, 'GBL-104210', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-24 hours'), 'ATTEMPT_FAILED', 'Uppsala'),
    (50, 'GBL-104210', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4 hours'), 'IN_LOCKER', 'Uppsala Central parcel locker'),
    (51, 'GBL-104211', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-20 hours'), 'MANIFESTED', 'Gothenburg'),
    (52, 'GBL-104211', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-15 hours'), 'COLLECTED', 'Gothenburg warehouse'),
    (53, 'GBL-104211', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-5 hours'), 'ADDRESS_QUERY', 'Havsgren Lines terminal Malmö'),
    (54, 'GBL-104213', strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-3 hours'), 'PRE_ADVICE', 'Gothenburg');

INSERT INTO exception_playbooks (exception_code, problem_label, recommended_action, priority)
VALUES
    ('ADDRESS_QUERY', 'Address needs confirmation',
     'Confirm the delivery address with the recipient before requesting another attempt.', 1),
    ('FAILED_ATTEMPT', 'Delivery attempt failed',
     'Contact the recipient to arrange another delivery attempt.', 2),
    ('DEPOT_HOLD', 'Parcel held at the depot',
     'Ask the carrier why the parcel is held and confirm the release requirements.', 3);

INSERT INTO delivery_exceptions
    (exception_id, shipment_reference, exception_code, details, reported_at_utc, resolved_at_utc)
VALUES
    (1, 'GBL-104203', 'FAILED_ATTEMPT', 'The recipient was unavailable.',
     strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-21.5 hours'), NULL),
    (2, 'GBL-104204', 'DEPOT_HOLD', 'The carrier needs release instructions.',
     strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-39 hours'), NULL),
    (3, 'GBL-104211', 'ADDRESS_QUERY', 'The building entrance needs confirmation.',
     strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4.5 hours'), NULL),
    (4, 'GBL-104211', 'DEPOT_HOLD', 'The parcel will remain at the depot until the address is confirmed.',
     strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4 hours'), NULL),
    (5, 'GBL-104211', 'FAILED_ATTEMPT', 'An earlier contact attempt is complete.',
     strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-12 hours'), strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-10 hours')),
    (6, 'GBL-104210', 'FAILED_ATTEMPT', 'The parcel is now available in the locker.',
     strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-23.5 hours'), strftime('%Y-%m-%dT%H:%M:%fZ', $now, '-4 hours'));
