# FivePD V2 Development Roadmap

This is the central planning document for FivePD V2. It tracks stabilization work, planned features, and longer-term ideas. A roadmap item is **not implemented** until it is delivered in code, passes the project checks, and is documented in a release.

## Current release and development status

- **Latest community release:** [FivePD v2.0.4 Community](https://github.com/darthrbrett/fivepd_v2/releases/tag/v2.0.4-community)
- **Active development branch:** `development/v2-stabilization`
- **Release workflow:** [GitHub Actions](https://github.com/darthrbrett/fivepd_v2/actions)
- Community releases are prereleases and should be tested on a development server before production use.

## Current stabilization priorities

These are the near-term priorities before expanding into larger systems.

- [ ] Make department selection, joining, and leaving reliable and clear.
- [ ] Make on-duty/off-duty actions easy to discover; provide direct commands as a fallback to the dispatch menu.
- [ ] Verify unit creation, joining, callsign assignment, and unit status updates in a live FiveM server.
- [ ] Improve MDT layout, scrolling, labels, and small-screen behavior.
- [ ] Verify reports, charges, citations, and configuration behavior end-to-end.
- [ ] Keep startup, database initialization, and resource packaging reliable.
- [ ] Add regression tests for every repaired workflow where practical.

## Planned feature roadmap

### 1. Radio interface and unit status

**Status:** Planned

- Dedicated in-game radio interface with push-to-talk.
- Configurable radio channels and department-specific access.
- Clear unit status controls and status history.
- Common statuses such as 10-8 (available), 10-6 (busy), 10-7 (out of service), and 10-23 (on scene).
- Text-based radio messages as a fallback when voice is unavailable.

### 2. AI dispatcher

**Status:** Planned — after core stabilization

- On-duty greetings and radio checks.
- Voice announcements and matching text dispatch messages.
- Call assignments, acknowledgements, updates, and call-clearance handling.
- Dispatch decisions based on officer location, department, unit availability, and configured dispatch areas.
- Configurable dispatcher personality, voice, and announcement frequency.

### 3. Dynamic call generation and support requests

**Status:** Planned

- Generate and prioritize calls based on configured callout pools and server activity.
- Assign calls to eligible units and prevent unsuitable duplicate assignments.
- Allow officers to request backup, EMS, and tow assistance through dispatch/radio workflows.
- Track response, arrival, scene, and clear status.

### 4. AI backup and support units

**Status:** Planned

- Allow officers to request AI patrol backup through the in-game interaction, radio, or dispatch system.
- Spawn or assign nearby AI units from configurable departments and patrol areas.
- Give responding units believable dispatch acknowledgements, sirens/lights behavior, routes, and arrival notifications.
- Support configurable response types, including routine assistance, urgent backup, perimeter support, and scene security.
- Have AI units assist safely at scenes, follow officer instructions where practical, and disengage or return to patrol when cleared.
- Prevent duplicate assignments and track each AI unit's response and status.
- Add server-owner controls for unit availability, response distance, driving behavior, dispatch frequency, and performance limits.
- Keep AI backup optional and separate from player-controlled backup requests.

### 5. Two-way voice interaction

**Status:** Planned — optional capability

- Optional speech-to-text radio commands.
- Optional spoken dispatcher responses.
- Text-only fallback so voice services are never required to use core FivePD features.
- Server-owner controls for enabling, disabling, and configuring voice features.

### 6. Ped interaction and interview system

**Status:** Planned

- Add a dedicated nearby-ped interaction flow with a clear talk/interview prompt.
- Provide selectable questions for identification, destination, activity, and witnessed events.
- Use contextual, varied built-in responses based on the ped's cooperation, demeanor, and the active callout; do not require an external AI service.
- Support suspect questioning during callouts, including follow-up questions and inconsistent statements.
- Allow peds to cooperate, become nervous, refuse to answer, provide misleading answers, or flee where appropriate.
- Record statements and interview outcomes so officers can attach them to incident reports and the MDT.
- Keep searches, consent, detention, and arrest as distinct actions with appropriate gameplay rules.
- Consider optional AI-generated dialogue as a later enhancement, with a reliable built-in dialogue fallback and server-owner controls.

### 7. AI patrol units

**Status:** Long-term idea

- Optional AI patrol units and coordinated responses.
- AI backup and scene support.
- Ambient radio traffic and dispatch chatter.
- Server-owner controls for density, behavior, and performance impact.

### 8. MDT / CAD integration

**Status:** Planned

- Synchronize radio traffic, call assignments, unit status, and incident history with the MDT.
- Searchable dispatch and call history.
- Department-specific configuration and permissions.
- Auditable status and assignment changes.

## Charges, citations, reports, and custody

**Status:** Existing foundations; further integration and live testing required.

- Keep charges and citations customizable by server owners.
- Improve report workflows and connect report data to incidents and involved persons.
- Validate fine and jail-time calculations against configured charges.
- Treat actual fine collection, jail transport, and custody enforcement as separate features until implemented and tested.

## Callout framework

**Status:** Starter framework exists; expansion required.

- Maintain a clear base callout structure and documented extension points.
- Add validated examples for callout authors.
- Implement and test suspect/vehicle spawning, pursuit behavior, cleanup, and callout completion before describing the framework as production-ready.

## Development and release principles

1. Stabilization and regressions come before large new systems.
2. Keep changes on `development/v2-stabilization`; do not push unfinished work to `master`.
3. Run the full CI workflow before publishing a community release.
4. Clearly distinguish code-complete, CI-verified, and live-server-tested features.
5. Preserve previous release assets so server owners can roll back.
6. Back up resource files, configuration, and database before installing updates.
7. Keep optional systems modular and configurable, and avoid making external voice services mandatory.

## Completed work and release history

Use [GitHub Releases](https://github.com/darthrbrett/fivepd_v2/releases) for the authoritative list of shipped changes and downloadable versions. Move roadmap items to completed only after the corresponding implementation and verification are recorded in a release.
