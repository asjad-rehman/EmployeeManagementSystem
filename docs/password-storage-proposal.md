# Password storage improvement proposal

**Scope.** A separate migration for the academic SQLite prototype. This proposal changes no application code or database.

## Target design

Use a maintained password-hashing implementation with Argon2id. Benchmark its parameters on each supported platform, store a versioned hash string with a per-account random salt, and retain support for verifying older supported versions during migration. If a platform cannot use a maintained Argon2id implementation, evaluate .NET's PBKDF2 support with a documented, benchmarked work factor before selecting a fallback.

## Migration

1. Identify existing records by a strict legacy format check. New and reset credentials use the new format immediately.
2. On a successful legacy sign-in, verify using a fixed-time comparison, then derive and store the new hash. Use a transaction or conditional update against the old stored value so two sign-ins cannot overwrite a concurrent password reset.
3. Require a reset for records that do not migrate by a published cutoff. Revoke any active sessions after a reset where sessions exist. Use backups and a staged pilot with synthetic accounts before enabling migration.
4. Prevent accidental downgrade. Roll back app binaries only with a build that can verify both formats. Never log passwords, salts together with derived values, or hash material.

## Acceptance checks

Cover correct and incorrect passwords per version, independent salts for identical passwords, upgrade on successful legacy sign-in, failure without mutation, concurrent reset and login, malformed stored data, recovery and rollback. Confirm login latency is acceptable on the slowest supported target. No production use is implied.
