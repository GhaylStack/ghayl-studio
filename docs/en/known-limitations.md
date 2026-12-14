# Known limitations

Design 1–12 text, date, choice or reference fields. Personal record filtering covers the loaded page of up to 100 authorized rows. The shared register searches all authorized current entries in the selected unit and collection before returning 25 matches per page. Large collections require a scan for the exact total. Layout restoration creates a new compatible release. No destructive rollback, arbitrary code, ad hoc SQL, custom HTTP requests or external writes or general page designer.

## Access boundary

Use a requester with an active unit grant and a separate reviewer with `Permissions.Workflows.Approve` on an active approval path.

The dashboard shows up to 100 recent personal records. Check authorization for each detail view.

## Deployment decision

The browser tests use simulated HTTP responses. Verify real persistence, access denial, backups and recovery in your environment before handling operational records.

[Testing](testing.md) · [Roadmap](roadmap.md)
