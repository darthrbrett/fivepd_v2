# FivePD V2

FivePD V2 is a community-maintained FiveM police roleplay resource. This repository contains the source code and community release packages.

> **Current release:** [FivePD v2.0.4 Community](https://github.com/darthrbrett/fivepd_v2/releases/tag/v2.0.4-community)  
> Community builds are prereleases. Test on a development server and back up your resource and database before updating.

## Downloads

- **[Download the latest community release](https://github.com/darthrbrett/fivepd_v2/releases/latest)**
- [All releases and previous versions](https://github.com/darthrbrett/fivepd_v2/releases)
- [Development branch](https://github.com/darthrbrett/fivepd_v2/tree/development/v2-stabilization)
- [Build and test status](https://github.com/darthrbrett/fivepd_v2/actions)
- **[FivePD V2 development roadmap](FUTURE-ROADMAP.md)**

## Installing or updating

1. Stop your FiveM server.
2. Back up your existing `fivepd` resource folder and database.
3. Download the ZIP from the release page and extract it.
4. Place the packaged `fivepd` resource in your server's resources directory. Keep the resource folder name consistent with your server configuration.
5. Review the extracted `Config/general.yaml` and make sure the database settings match your MySQL or MariaDB server.
6. Add or confirm `ensure fivepd` in your server configuration.
7. Start the server and review the console for FivePD startup or database errors.
8. Open the MDT in game, check that departments load, join your department, and use the dispatch/status menu's **10-8 (In service)** option to go on duty.

Do not overwrite your database when installing an update. Keep a backup of your configuration and merge any local customizations into the new release configuration as needed.

## First-time setup

- FivePD requires a working database. The default configuration is in `Config/general.yaml`.
- Configure the database type, host/address, port, database name, username, and password to match the database service you actually run.
- Ensure the database service is running before starting FivePD.
- On first startup, FivePD initializes its database infrastructure and seeds the default department when needed.
- Once in game, open the MDT, select a department, and join it. Use the dispatch/status menu to set yourself 10-8.

### Database configuration

The shipped `general.yaml` currently uses these defaults:

```yaml
Database:
  Type: mysql
  Name: fivepd
  Address: 127.0.0.1
  Port: 3307
  User: root
  Password: root
```

These are example defaults, not universal credentials. Change them to match your MySQL or MariaDB installation. Do not expose a database port publicly, and use a secure password for any live server.

## In-game help

Use `/fpdhelp` in game to display the available FivePD commands.

Duty controls are also available directly in chat:

- `/fpdonduty` — go on duty (10-8). You must have joined a department first.
- `/fpdoffduty` — go off duty (10-7).

You can also use the dispatch menu's **10-8** and **10-7** status options. Some administrative commands require the appropriate permissions.

## Current development focus

The stabilization branch is focused on reliable startup, database setup, department selection and duty flow, MDT usability, localization, and lean release packaging.

Planned work includes an AI dispatcher and interactive radio system. These are roadmap items and are **not** included as completed features in v2.0.4.

## Building from source

The repository includes the .NET server/client projects and the FivePD NUI project.

1. Install the .NET SDK required by the solution and Node.js/npm.
2. Restore and build the .NET solution.
3. From `src/FivePD.Nui/`, install dependencies with `npm install`.
4. Run the NUI tests and production build using the scripts defined in that project's `package.json`.
5. Use the repository's GitHub Actions workflow as the reference for the supported CI build, tests, packaging, and release process.

The GitHub Actions workflow on `development/v2-stabilization` builds and tests the projects, builds the production NUI, assembles the resource ZIP, and verifies the package before publishing a community prerelease.

## Localization

Localization source files are maintained under `src/FivePD.Localization`; generated runtime localization files are included in the resource package under `Localizations`. Follow the existing key naming conventions and run the localization build before packaging changes.

## Contributing and reporting problems

Please include the following when reporting a problem:

- FivePD release or commit being tested.
- FiveM server artifact/build and framework details, if relevant.
- Relevant FivePD server console output.
- Steps to reproduce the issue and what you expected to happen.
- Whether the issue also occurs with a clean configuration.

Back up your server and test changes on a development server before using them in production.
