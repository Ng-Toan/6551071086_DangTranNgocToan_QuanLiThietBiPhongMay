-- SQLite schema for Lab Manager. Store dates as ISO 8601 text (YYYY-MM-DD).
-- Every application connection must execute PRAGMA foreign_keys = ON.
PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

CREATE TABLE rooms (
    room_id       INTEGER PRIMARY KEY,
    room_code     TEXT NOT NULL UNIQUE,
    room_name     TEXT NOT NULL,
    capacity      INTEGER NOT NULL CHECK (capacity > 0),
    location      TEXT,
    notes         TEXT,
    CHECK (length(trim(room_code)) > 0),
    CHECK (length(trim(room_name)) > 0)
);

CREATE TABLE devices (
    device_id      INTEGER PRIMARY KEY,
    device_code    TEXT NOT NULL UNIQUE,
    device_name    TEXT NOT NULL,
    category       TEXT NOT NULL,
    room_id        INTEGER NOT NULL REFERENCES rooms(room_id) ON DELETE RESTRICT,
    status         TEXT NOT NULL DEFAULT 'available'
                   CHECK (status IN ('available', 'faulty', 'repairing', 'retired')),
    notes          TEXT,
    CHECK (length(trim(device_code)) > 0),
    CHECK (length(trim(device_name)) > 0),
    CHECK (length(trim(category)) > 0)
);

CREATE INDEX idx_devices_room ON devices(room_id);
CREATE INDEX idx_devices_status ON devices(status);

CREATE TABLE repair_tickets (
    ticket_id            INTEGER PRIMARY KEY,
    ticket_code          TEXT NOT NULL UNIQUE,
    device_id            INTEGER NOT NULL REFERENCES devices(device_id) ON DELETE RESTRICT,
    reported_on          TEXT NOT NULL,
    fault_description    TEXT NOT NULL,
    status               TEXT NOT NULL DEFAULT 'reported'
                         CHECK (status IN ('reported', 'repairing', 'completed')),
    repair_started_on    TEXT,
    repair_completed_on  TEXT,
    repair_result        TEXT,
    CHECK (length(trim(ticket_code)) > 0),
    CHECK (length(trim(fault_description)) > 0),
    CHECK (
        (status = 'reported' AND repair_started_on IS NULL AND repair_completed_on IS NULL)
        OR (status = 'repairing' AND repair_started_on IS NOT NULL AND repair_completed_on IS NULL)
        OR (status = 'completed' AND repair_started_on IS NOT NULL
            AND repair_completed_on IS NOT NULL AND repair_result IS NOT NULL
            AND length(trim(repair_result)) > 0)
    ),
    CHECK (repair_started_on IS NULL OR repair_started_on >= reported_on),
    CHECK (repair_completed_on IS NULL OR repair_completed_on >= repair_started_on)
);

-- A device can have only one ticket that is still open.
CREATE UNIQUE INDEX uq_open_ticket_per_device
    ON repair_tickets(device_id)
    WHERE status IN ('reported', 'repairing');
CREATE INDEX idx_tickets_reported_on ON repair_tickets(reported_on);

CREATE TABLE repair_events (
    event_id      INTEGER PRIMARY KEY,
    ticket_id     INTEGER NOT NULL REFERENCES repair_tickets(ticket_id) ON DELETE RESTRICT,
    occurred_at   TEXT NOT NULL,
    event_type    TEXT NOT NULL CHECK (event_type IN ('reported', 'started', 'completed', 'note')),
    details       TEXT NOT NULL,
    CHECK (length(trim(details)) > 0)
);

CREATE INDEX idx_repair_events_ticket_time ON repair_events(ticket_id, occurred_at);

CREATE TABLE usage_schedules (
    schedule_id   INTEGER PRIMARY KEY,
    room_id       INTEGER NOT NULL REFERENCES rooms(room_id) ON DELETE RESTRICT,
    usage_date    TEXT NOT NULL,
    shift         TEXT NOT NULL CHECK (shift IN ('morning', 'afternoon', 'evening')),
    user_name     TEXT NOT NULL,
    purpose       TEXT NOT NULL,
    status        TEXT NOT NULL DEFAULT 'booked'
                  CHECK (status IN ('booked', 'completed', 'cancelled')),
    created_at    TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CHECK (length(trim(user_name)) > 0),
    CHECK (length(trim(purpose)) > 0)
);

-- A cancelled booking frees the room/date/shift slot for a new booking.
CREATE UNIQUE INDEX uq_active_room_date_shift
    ON usage_schedules(room_id, usage_date, shift)
    WHERE status <> 'cancelled';
CREATE INDEX idx_schedules_date ON usage_schedules(usage_date);

CREATE TABLE schedule_devices (
    schedule_id  INTEGER NOT NULL REFERENCES usage_schedules(schedule_id) ON DELETE CASCADE,
    device_id    INTEGER NOT NULL REFERENCES devices(device_id) ON DELETE RESTRICT,
    PRIMARY KEY (schedule_id, device_id)
);

CREATE INDEX idx_schedule_devices_device ON schedule_devices(device_id);

-- Do not add unavailable equipment or equipment from another room to a schedule.
CREATE TRIGGER trg_schedule_devices_insert
BEFORE INSERT ON schedule_devices
BEGIN
    SELECT RAISE(ABORT, 'Schedule must be active')
      WHERE (SELECT status FROM usage_schedules WHERE schedule_id = NEW.schedule_id) = 'cancelled';
    SELECT RAISE(ABORT, 'Device is not available')
      WHERE (SELECT status FROM devices WHERE device_id = NEW.device_id) <> 'available';
    SELECT RAISE(ABORT, 'Device belongs to another room')
      WHERE (SELECT room_id FROM devices WHERE device_id = NEW.device_id)
            <> (SELECT room_id FROM usage_schedules WHERE schedule_id = NEW.schedule_id);
END;

CREATE TRIGGER trg_schedule_devices_update
BEFORE UPDATE OF schedule_id, device_id ON schedule_devices
BEGIN
    SELECT RAISE(ABORT, 'Schedule must be active')
      WHERE (SELECT status FROM usage_schedules WHERE schedule_id = NEW.schedule_id) = 'cancelled';
    SELECT RAISE(ABORT, 'Device is not available')
      WHERE (SELECT status FROM devices WHERE device_id = NEW.device_id) <> 'available';
    SELECT RAISE(ABORT, 'Device belongs to another room')
      WHERE (SELECT room_id FROM devices WHERE device_id = NEW.device_id)
            <> (SELECT room_id FROM usage_schedules WHERE schedule_id = NEW.schedule_id);
END;

-- Read model for the schedule grid and the overview screen.
CREATE VIEW v_schedule_summary AS
SELECT s.schedule_id, r.room_code, r.room_name, s.usage_date, s.shift,
       s.user_name, s.purpose, s.status,
       COUNT(sd.device_id) AS device_count
FROM usage_schedules AS s
JOIN rooms AS r ON r.room_id = s.room_id
LEFT JOIN schedule_devices AS sd ON sd.schedule_id = s.schedule_id
GROUP BY s.schedule_id;

-- Repair after booking can make an existing future schedule need attention.
CREATE VIEW v_schedule_device_conflicts AS
SELECT s.schedule_id, r.room_code, s.usage_date, s.shift,
       d.device_code, d.device_name, d.status AS device_status
FROM usage_schedules AS s
JOIN rooms AS r ON r.room_id = s.room_id
JOIN schedule_devices AS sd ON sd.schedule_id = s.schedule_id
JOIN devices AS d ON d.device_id = sd.device_id
WHERE s.status = 'booked'
  AND (d.status <> 'available' OR d.room_id <> s.room_id);

COMMIT;
