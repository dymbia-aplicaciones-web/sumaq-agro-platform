# Manual API examples

These files are designed for Rider's HTTP client. Requests write to the configured database: use a dedicated local test database. They do not constitute automatic end-to-end test evidence.

1. Configure MySQL and a Base64 JWT secret using the root README, then start the API.
2. Run iam.http registration and login to save iamEmail, iamUserId and iamToken in the local HTTP client session. The example registers a farmer.
3. Use subscriptions.http with demo payments enabled locally to activate SEED before creating an individual plot. Provider checkout requires its own sandbox setup.
4. farming.http creates the plot and campaign and reads its automatic ledger. Closure must run last. Polygon operations contact AgroMonitoring and require a configured key and valid coordinates.
5. crop.http requires a plot and report. Complete an inspection only after its scheduled time. Monitoring imports require an owned linked polygon.
6. profiles.http cooperative operations and certification.http writes require a director account. Register/sign in separately with ROLE_COOPERATIVE_DIRECTOR; a farmer token does not acquire director permissions by changing an ID.

For cooperative tests, configure farmerEmail, agronomistEmail, agronomistUserId and replacementAgronomistUserId as applicable. Use real local test accounts, accepted team invitations and a plot owned by the active linked member. The examples intentionally do not invent account or plot IDs.

The certificate issuance user must equal the authenticated director. Download the PDF before revocation for success; downloading it after revocation must return 409. Coffee cupping requires a separate weighed/sampled coffee batch.

Use actual IDs returned by prior operations. Sample dates and business identifiers must be valid and unique in your test data. Reuse the same clientSyncId when retrying the same expense intention; generating a new value represents a new expense. HTTP client UUID placeholders create new values on each manual execution.

Never commit JWTs, real passwords, HTTP client private environments or database dumps. Local test passwords in sample JSON are illustrative only. Keep secrets in User Secrets or private client configuration.

Canonical contracts: [integration index](../../docs/integration/http-contracts.md). The request route checker validates examples against the exported contract, including the conditional demo route; it does not validate every business precondition or execute requests.
