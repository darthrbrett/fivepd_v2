# FivePD V2 Future Roadmap

This document tracks planned ideas for future development. Items listed here are proposals and are not implemented unless explicitly marked otherwise.

## AI Dispatch and Interactive Police Radio

**Status:** Planned — future development, after current stabilization work.

Build an integrated dispatch and radio system so officers can communicate with an AI dispatcher and receive dynamic calls.

### Planned capabilities

- **AI dispatcher:** Voice announcements and text-based dispatch, including on-duty greetings, radio checks, call assignments, acknowledgements, and call-clearance handling.
- **Two-way radio:** In-game radio interface with push-to-talk, configurable channels, and department-specific channel access.
- **Voice interaction:** Optional speech-to-text commands and spoken responses, with a text-only fallback for players who do not use voice.
- **Dynamic call assignment:** Generate and assign calls using officer location, department, unit availability, and configured dispatch areas.
- **Unit status:** Track common statuses such as 10-8 (available), 10-6 (busy), 10-7 (out of service), and 10-23 (on scene).
- **Support requests:** Allow officers to request backup, EMS, or tow assistance through the radio and dispatch workflow.
- **AI units:** Later expansion for AI patrol units, response coordination, and radio chatter.
- **CAD integration:** Keep dispatch events, unit status, call history, and assignments synchronized with the MDT.

### Suggested implementation phases

1. Radio interface, channels, and basic status controls.
2. AI dispatcher announcements with a text-only fallback.
3. Call generation, assignment, acknowledgement, and clearance.
4. Optional two-way voice interaction and radio commands.
5. AI patrol units, backup coordination, and ambient radio chatter.
6. Full MDT/CAD history, configuration, and server-owner controls.

### Configuration goals

Server owners should be able to choose text-only dispatch, voice announcements, or full voice interaction; configure departments and channels; and enable or disable individual features. The system should be modular so voice services are optional and the core resource remains usable without them.

**Priority note:** Keep this on the future roadmap. Do not interrupt current stabilization and live-server fixes to begin this feature prematurely.
