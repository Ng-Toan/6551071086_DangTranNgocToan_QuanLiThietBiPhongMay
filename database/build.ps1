param([string]$OutputPath)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$databasePath = if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    Join-Path $PSScriptRoot 'lab_manager.db'
} else {
    [System.IO.Path]::GetFullPath($OutputPath)
}
if (Test-Path -LiteralPath $databasePath) {
    throw "Database already exists: $databasePath. Move it aside before rebuilding."
}

if (-not ('LabManagerSqliteBuilder' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

public static class LabManagerSqliteBuilder
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int ResultCallback(IntPtr context, int columnCount, IntPtr values, IntPtr names);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_open_v2(IntPtr filename, out IntPtr db, int flags, IntPtr vfs);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_exec(IntPtr db, IntPtr sql, ResultCallback callback,
                                           IntPtr context, out IntPtr errorMessage);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_close(IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_errmsg(IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void sqlite3_free(IntPtr pointer);

    private static void Execute(IntPtr db, string sql, ResultCallback callback)
    {
        IntPtr sqlPointer = Marshal.StringToCoTaskMemUTF8(sql);
        try
        {
            IntPtr errorPointer;
            int result = sqlite3_exec(db, sqlPointer, callback, IntPtr.Zero, out errorPointer);
            string error = errorPointer == IntPtr.Zero
                ? Marshal.PtrToStringUTF8(sqlite3_errmsg(db)) ?? "SQLite error"
                : Marshal.PtrToStringUTF8(errorPointer) ?? "SQLite error";
            if (errorPointer != IntPtr.Zero) sqlite3_free(errorPointer);
            GC.KeepAlive(callback);
            if (result != 0) throw new InvalidOperationException(error);
        }
        finally
        {
            Marshal.FreeCoTaskMem(sqlPointer);
        }
    }

    private static string QueryScalar(IntPtr db, string sql)
    {
        string value = null;
        ResultCallback callback = (context, count, values, names) =>
        {
            if (count > 0)
            {
                IntPtr item = Marshal.ReadIntPtr(values);
                value = item == IntPtr.Zero ? null : Marshal.PtrToStringUTF8(item);
            }
            return 0;
        };
        Execute(db, sql, callback);
        return value;
    }

    private static void ExpectRejected(IntPtr db, string sql, string expectedError)
    {
        Execute(db, "SAVEPOINT rule_test;", null);
        try
        {
            try
            {
                Execute(db, sql, null);
                throw new InvalidOperationException("Rule test unexpectedly succeeded.");
            }
            catch (InvalidOperationException ex)
            {
                if (!ex.Message.Contains(expectedError, StringComparison.Ordinal)) throw;
            }
        }
        finally
        {
            Execute(db, "ROLLBACK TO rule_test; RELEASE rule_test;", null);
        }
    }

    public static string Create(string path, string schema, string seed)
    {
        IntPtr pathPointer = Marshal.StringToCoTaskMemUTF8(path);
        IntPtr db;
        try
        {
            int result = sqlite3_open_v2(pathPointer, out db, 6, IntPtr.Zero);
            if (result != 0) throw new InvalidOperationException("Could not open SQLite database.");
        }
        finally
        {
            Marshal.FreeCoTaskMem(pathPointer);
        }

        try
        {
            Execute(db, schema, null);
            Execute(db, seed, null);
            if (QueryScalar(db, "PRAGMA integrity_check;") != "ok")
                throw new InvalidOperationException("SQLite integrity check failed.");
            if (QueryScalar(db, "PRAGMA foreign_key_check;") != null)
                throw new InvalidOperationException("SQLite foreign key check failed.");
            if (QueryScalar(db, "SELECT room_name FROM rooms WHERE room_code = 'PM01';") != "Phòng máy 1")
                throw new InvalidOperationException("UTF-8 sample data check failed.");
            if (QueryScalar(db, "SELECT count(*) FROM v_schedule_device_conflicts;") != "0")
                throw new InvalidOperationException("Sample schedules contain unavailable devices.");
            ExpectRejected(db,
                "INSERT INTO usage_schedules(room_id, usage_date, shift, user_name, purpose) VALUES (1, '2026-12-14', 'afternoon', 'Test', 'Duplicate');",
                "UNIQUE constraint failed");
            ExpectRejected(db, "INSERT INTO schedule_devices(schedule_id, device_id) VALUES (1, 2);",
                "Device is not available");
            ExpectRejected(db, "INSERT INTO schedule_devices(schedule_id, device_id) VALUES (1, 5);",
                "Device belongs to another room");
            ExpectRejected(db,
                "INSERT INTO devices(device_code, device_name, category, room_id) VALUES ('TEST', 'Test', 'Test', 999);",
                "FOREIGN KEY constraint failed");
            return "rooms=" + QueryScalar(db, "SELECT count(*) FROM rooms;")
                 + ", devices=" + QueryScalar(db, "SELECT count(*) FROM devices;")
                 + ", repair_tickets=" + QueryScalar(db, "SELECT count(*) FROM repair_tickets;")
                 + ", usage_schedules=" + QueryScalar(db, "SELECT count(*) FROM usage_schedules;")
                 + ", rules=ok";
        }
        finally
        {
            sqlite3_close(db);
        }
    }
}
'@
}

try {
    $schema = [System.IO.File]::ReadAllText((Join-Path $PSScriptRoot 'schema.sql'))
    $seed = [System.IO.File]::ReadAllText((Join-Path $PSScriptRoot 'seed.sql'))
    $summary = [LabManagerSqliteBuilder]::Create($databasePath, $schema, $seed)
    Write-Output "Created $databasePath ($summary)"
}
catch {
    # This script only removes the new, incomplete file it just attempted to create.
    if (Test-Path -LiteralPath $databasePath) {
        Remove-Item -LiteralPath $databasePath -Force
    }
    throw
}
