# Charges, citations, and reports

FivePD loads the offense catalogs from these files when the server starts:

- `charges.yaml` — criminal charge options used by arrest reports
- `citations.yaml` — traffic citation options used by tickets

Each entry has a stable numeric `Id`, a `Code`, a display `Name`, a `Category`, a default `Fine`, a suggested `JailTimeMinutes`, and an `Enabled` flag. Set `Enabled: false` to remove an entry from the selector. Keep IDs unique within and across the two catalogs.

## Arrest reports

- Officers can select multiple charges from the configured catalog.
- The report stores the selected charge IDs.
- Total fine and total suggested jail time are calculated from the selected catalog entries when the report is submitted.
- The calculated totals are saved with the report and displayed as report fields.
- The officer still supplies the arrest date, linked people, and narrative.

## Traffic citations

- Officers can select multiple citations from the configured catalog.
- The offense description is populated from the selected citation names.
- The fine is calculated as the sum of the selected citation fines when the ticket is submitted.
- The officer still supplies the ticket location.

These totals are report values only. This change does not automatically charge a player's bank account, issue jail time in-game, or apply an enforcement action. Older single-selection fields are retained in existing databases for compatibility but are no longer used by the updated forms.

## Existing report system

The MDT already includes Reports pages for incident reports and arrest reports. They are stored using FivePD's existing variable-data system and support viewing, pagination, and manager/admin editing and deletion. Incident reports capture the incident link and narrative description; arrest reports capture linked people, arrest date, and narrative.

This update does not yet add supervisor approval, e-signatures, or printable PDF exports.

Restart the FivePD resource after editing the YAML catalogs so the server reloads the configuration.
