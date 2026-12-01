# Charges, citations, and reports

FivePD loads the offense catalogs from these files when the server starts:

- `charges.yaml` — Iowa criminal charge options used by arrest reports
- `citations.yaml` — Iowa traffic citation options used by tickets

The starter catalogs are based on the **2026 Iowa Code** and the **July 2026 Iowa Compendium of Scheduled Violations and Scheduled Fines**. They are a practical roleplay reference, not a substitute for the full statute, current court rules, or legal review. Officers must select the correct subsection and consider facts that affect the offense level, enhancements, and mandatory court appearances.

## Criminal charges

Each charge includes an Iowa Code citation and an offense-level category. Some statutes have multiple possible classifications depending on injury, value, weapon use, prior convictions, or other circumstances. The catalog identifies those variations where applicable; it does not attempt to decide the correct charge automatically.

The `Fine` and `JailTimeMinutes` fields in `charges.yaml` are **FivePD gameplay defaults only**. They are not Iowa statutory fine amounts, sentencing ranges, or real-world incarceration conversions. Server owners can change them to fit their roleplay economy and jail system.

## Traffic citations

Citation `Fine` values are the **scheduled base fines** listed in the July 2026 compendium. Each citation also carries configurable `SurchargePercent` (default 15) and `CourtCost` (default $55) values. The MDT calculates and records these separately:

- **Base scheduled fine** — sum of the selected citation base fines
- **Crime services surcharge** — configured percentage of the combined base fine
- **Scheduled-violation court cost** — applied once to the ticket, not once per selected line
- **Total amount due** — base fine + surcharge + court cost

The total is calculated when the ticket is submitted and stored with the ticket. The ticket form hides calculated fields during entry and shows the itemized amounts on the saved ticket. The calculation is intended for scheduled violations; do not use it for a non-scheduled offense or a citation requiring a mandatory court appearance.

Important compendium rules that officers and server owners should account for:

- Scheduled violations generally add a 15% crime-services surcharge and $55 scheduled-violation court cost to the base fine. Parking ordinance citations have a separate cost calculation and are not included in the current catalog.
- Speeding from 21 through 50 MPH over is represented by individual catalog entries at the exact scheduled amount ($140 at 21 over, increasing by $5 for each additional MPH). Speeds above 50 MPH are not represented as payable entries in this catalog and should be handled using the current compendium and court-appearance rules.
- Moving violations in road work zones can have doubled fines; speeding has its own road-work-zone schedule.
- Some circumstances require a court appearance rather than a payable scheduled citation, including certain death, serious-injury, accident, immediate-threat, and other statutory situations.
- Some offenses listed in the compendium are non-scheduled and require court handling; they should not be treated as ordinary pay-by-mail citations.

Do not infer that a listed base fine is the full amount due. Consult the current compendium and the applicable Iowa Code section before issuing a real citation.

## Customization

Each entry has a stable numeric `Id`, a `Code`, a display `Name`, a `Category`, a default `Fine`, a suggested `JailTimeMinutes`, and an `Enabled` flag. Citation entries also support `SurchargePercent` and `CourtCost` (defaults: 15 and 55). Set `Enabled: false` to remove an entry from the selector. Keep IDs unique within and across the two catalogs.

## Arrest reports

- Officers can select multiple charges from the configured catalog.
- The report stores the selected charge IDs.
- Total gameplay fine and suggested gameplay jail time are calculated from the selected catalog entries when the report is submitted.
- The calculated totals are saved with the report and displayed as report fields.
- The officer still supplies the arrest date, linked people, and narrative.

## Traffic citations

- Officers can select multiple citations from the configured catalog.
- The offense description is populated from the selected citation names.
- The base fine, surcharge, court cost, and total due are calculated when the ticket is submitted.
- The court cost is applied once per ticket. If a future catalog includes multiple court-cost types on one ticket, the current calculation uses the first selected citation's court-cost setting.
- The officer still supplies the ticket location.

These totals are report values only. This does not automatically charge a player's bank account, issue jail time in-game, or apply an enforcement action. Older single-selection fields are retained in existing databases for compatibility but are no longer used by the updated forms.

## Existing report system

The MDT already includes Reports pages for incident reports and arrest reports. They are stored using FivePD's existing variable-data system and support viewing, pagination, and manager/admin editing and deletion. Incident reports capture the incident link and narrative description; arrest reports capture linked people, arrest date, and narrative.

This update does not yet add supervisor approval, e-signatures, or printable PDF exports.

Restart the FivePD resource after editing the YAML catalogs so the server reloads the configuration.
