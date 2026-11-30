---
name: maui-employee-ess
description: Build the PeopleFlow .NET MAUI mobile app exclusively for employees, with limited self-service permissions and secure ASP.NET Core API access.
---

# PeopleFlow MAUI Employee Self-Service

The mobile app is for employees only. It is not the HR admin app and must not expose HR management screens.

## Allowed capabilities (subject to server authorization)

- View own profile and permitted employment information.
- View own confirmed attendance history.
- View own applicable leave balances/policies.
- Submit, cancel when policy permits, and track leave requests.
- View own permitted documents and notifications.
- Submit a personal-data correction request.

## Forbidden capabilities

- Mobile check-in/check-out or claims of location-based attendance proof.
- Creating/editing official employee records directly.
- Viewing other employees' records.
- HR import, attendance import, manager audit or admin configuration.

## Architecture

- Use MVVM and CommunityToolkit.Mvvm where appropriate.
- ViewModels must not access EF Core/database directly.
- Consume ASP.NET Core API through typed services/clients.
- Store tokens using platform secure storage; never store passwords/secrets in plain preferences.
- Use cancellation, loading and error states for network operations.
- Keep API base URL configurable per environment; app runs independently from Aspire.
- Do not assume Aspire MAUI integration is stable across SDK versions.

## Authorization and privacy

- API is the security boundary; hiding a button is not authorization.
- Derive employee identity from authenticated token/session, not an EmployeeId supplied by the client.
- Each endpoint returns only the signed-in employee's allowed data.
- Clear sensitive cached data on logout/account switch.
- Never log tokens, documents, national IDs or full sensitive payloads.
- Handle expired sessions and revoked accounts safely.

## UX

Prioritize profile, leave request/status/balance, confirmed attendance history and notifications. Provide clear validation/confirmation. Support RTL/LTR and shared theme/animation tokens.

## Tests

Test own-record access, attempts to access another employee's IDs, token expiry, logout data clearing, leave validation, retry and network failure states.
