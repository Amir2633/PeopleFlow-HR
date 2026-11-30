---
name: audit-security-governance
description: Implement PeopleFlow tenant-safe security, HR accountability, immutable audit history, manager oversight, sensitive-data access and import/export traceability.
---

# Audit, Security and Data Governance

Use whenever implementing employee data, attendance, leave, import/export, permissions, sensitive data, archive/delete or manager monitoring.

## Approval and oversight model

- HR users execute and approve routine HR data operations within their permissions.
- Do not require a second manager approval for every ordinary import/edit.
- Managers inspect permitted activity and can review, flag or request correction.
- Manager review is not a prerequisite for routine operations and cannot rewrite the original operation.
- Leave approvals are a separate workflow configured by company policy.

## Audit event fields

Record event ID, company/tenant, actor user, action, entity type/ID, UTC timestamp, correlation/trace ID, required reason, source (manual/import/integration/system), safe old/new field diff, related import/export/file IDs and outcome. Audit create, update, archive/delete, approve/reject, correction, import, export/download, permission changes and sensitive-data access. Record security failures separately.

## Integrity and transaction handling

- Audit creation is not best-effort fire-and-forget.
- Persist business changes and audit events in one reliable transaction when possible; use an outbox/durable mechanism otherwise.
- Audit records are append-only from ordinary application roles.
- Do not expose update/delete endpoints for audit events.
- For stronger tamper evidence, store signed checkpoints/append-only copies in independent storage with separate credentials. Hash chaining alone is insufficient against a privileged DBA who can rewrite the entire chain.
- Test failed business transactions do not produce misleading success events.

## Manager oversight

Provide filters by actor, date, entity, action, department and risk category. Show before/after changes while masking fields the manager may not view. Support Unreviewed, Reviewed, Flagged, Correction Requested and Resolved states. Every review/flag/comment is a new audit event.

## Import/export traceability

Imports: uploader, original filename, private storage reference, SHA-256 hash, source type, timestamps, batch counts, approver and links to affected entities.

Exports: requester, authorized purpose, dataset, filters/scope, record count, generated file hash/reference, generation/download events where observable and recipient if sent through the app. Apply least-privilege export permissions and optional watermarking.

Do not claim visibility into copying, screenshots or sharing outside the application after download.

## Security controls

- Enforce tenant isolation in every query and command.
- Use per-user accounts; never shared HR logins.
- Apply least privilege and MFA for privileged accounts where available.
- Protect secrets; never commit credentials.
- Use HTTPS, encryption at rest/backups and private file storage.
- Mask national IDs, bank details and sensitive fields in ordinary logs/views.
- Enforce authorization server-side; UI hiding is not security.
- Quarantine/scan/limit uploaded files and parse in isolation.
- Protect exports and audit sensitive access.
- Apply retention/deletion/anonymization rules consistent with applicable law and policy.

## Human error and suspicious behavior

The system can establish who performed an action, when, using which source and what changed. It cannot independently prove an external document is genuine or a person lied. Treat unusual patterns as review signals, not proof of misconduct.

## Tests

Test missing audit events, tampering attempts, cross-tenant access, sensitive-field masking, export permissions, permission changes, archive/recovery and manager scope.
