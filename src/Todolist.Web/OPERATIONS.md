# Operations

The application requires HTTPS, a persistent SQLite file, and a durable logging
provider in production. Set `ConnectionStrings__TodoDb` to the mounted database
path, `Jwt__SigningKey` to a secret base64-encoded random key of at least 32
bytes, and `APPLICATIONINSIGHTS_CONNECTION_STRING` in the deployment secret
store. Never commit these values or include them in logs.

Configure the Application Insights workspace/table retention for at least 90
days before production traffic. This is a deployment setting; the repository
cannot enforce or verify the remote workspace retention. Audit events are stored
in SQLite without an automatic purge, so keep the database and backups for at
least 90 days. Back up the database before applying reviewed EF Core migrations
and verify restoration on a separate copy. Check that the mounted database path
survives deployment replacement. Treat remote retention and restore checks as
production release gates.

Serve HTTPS directly at the host and redirect HTTP to HTTPS. A reverse proxy
deployment requires trusted forwarded-header configuration before use; the
current app has no proxy-specific trust list. Keep the JWT
signing key in the deployment secret store. The operator-only `--seed-admin`
mode prompts for email and reads the password with `Console.ReadKey(intercept:
true)` so it is not echoed; run it from an interactive terminal. No default
admin password is provisioned.

Use `ILogger` with structured properties. Information records normal flows,
Warning records recoverable anomalies, Error records failures requiring operator
attention, and Critical records failures that prevent service operation. Do not
log passwords, JWTs, or task notes. Development uses Console logging; Production
uses Application Insights. The production configuration suppresses normal EF
command logging and enables adaptive sampling. Audit events are persisted in
the database independently of sampled telemetry.

This SQLite deployment is designed for one application process. Task writes
are serialized within that process to avoid lock contention under the 20-user
load profile. Multiple application processes sharing the same SQLite file need
a separate concurrency design and performance validation.
