# Charges, citations, and reports

FivePD loads the offense catalogs from these files when the server starts:

- `charges.yaml` — criminal charge options used by arrest reports
- `citations.yaml` — traffic citation options used by tickets

Each entry has a stable numeric `Id`, a `Code`, a display `Name`, a `Category`, a default `Fine`, a suggested `JailTimeMinutes`, and an `Enabled` flag. Set `Enabled: false` to remove an entry from the selector. Keep IDs unique within and across the two catalogs.

The MDT ticket form exposes the citation catalog selector while preserving its existing free-text offense and fine fields for compatibility with older saved tickets. The arrest report form exposes the charge catalog selector and a jail-time field. Officers can still enter the actual fine and narrative in the existing form fields.

## Existing report system

The MDT already includes Reports pages for incident reports and arrest reports. They are stored using FivePD's existing variable-data system and support viewing, pagination, and manager/admin editing and deletion. Incident reports currently capture the incident link and narrative description; arrest reports capture linked people, arrest date, and narrative. This catalog update adds charge selection to arrest reports and citation selection to tickets; it does not yet add multi-charge booking, automatic fine calculation, e-signatures, supervisor approval, or printable PDF exports.

Restart the FivePD resource after editing the YAML catalogs so the server reloads the configuration.
