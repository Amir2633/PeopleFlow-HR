---
name: attendance-import-processing
description: Implement PeopleFlow attendance ingestion from external devices/files, raw event preservation, schedule calculations, exception review, HR confirmation and audited adjustments.
---

# Attendance Import and Processing

Use for attendance sources, device files, raw events, shifts, daily calculations, adjustments, period finalization and reports.

## Product constraints

- Do not implement employee mobile check-in/check-out.
- Attendance comes from HR entry or external devices/software/files (Excel/CSV).
- PeopleFlow does not claim to prove physical presence; it records supplied source data and processes it.
- HR reviews and confirms calculated records.

## Keep data concepts separate

1. Attendance source and configuration.
2. Import batch/file provenance.
3. Raw attendance event as received (immutable).
4. Daily attendance calculation based on events, schedule and policies.
5. Adjustment: explicit HR correction linked to the original event/record.
6. Period finalization: HR confirmation that results are ready for reporting/export.

Never overwrite/delete raw events during correction. Create an adjustment with old/new values, reason, user and timestamp.

## Processing workflow

1. Upload/receive file and record source/batch metadata.
2. Validate file security, type, size and expected structure.
3. Parse into staging and preserve original rows/raw timestamps.
4. Map external employee/device identifiers within the same tenant.
5. Detect duplicate events and replays using stable source IDs where available.
6. Apply employee schedules, shift rules, holidays and approved leave.
7. Calculate summaries using company time zone and explicit policy rules.
8. Flag missing punches, unexpected times, ambiguous shifts, unmapped employees and exceptions.
9. Present results for HR review; missing events alone do not prove absence.
10. HR confirms valid records and creates reasoned adjustments.
11. Finalize period and generate reports from confirmed data.
12. Preserve source, calculation version, policy version and audit history.

## Business safeguards

- Late arrival, early departure, break and overtime are policy-driven.
- Late checkout is not automatically approved overtime.
- Approved leave/holiday must be considered before absence classification.
- Device outage, missing file data and unmapped employee IDs require review.
- Handle overnight shifts, timezone boundaries and multiple punches explicitly.
- Reprocessing must be idempotent and identify recalculated summaries.
- A finalized period cannot be silently rewritten; use a controlled reopen/correction workflow.

## Tests

Cover duplicate imports, overnight shifts, time zones, approved leave, holidays, missing punches, device outage, multiple punches, manual adjustments, finalization, reprocessing and audit preservation.
