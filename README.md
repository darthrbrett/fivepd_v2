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
5. The default configuration uses SQLite and works without installing or configuring MySQL/MariaDB. Keep `Database.Type: sqlite` unless you intentionally want an external database.
6. Add or confirm `ensure fivepd` in your server configuration.
7. Start the server and review the console for FivePD startup or database errors.
8. Open the MDT in game, check that departments load, join your department, and use the dispatch/status menu's **10-8 (In service)** option to go on duty.

Do not overwrite your database when installing an update. Keep a backup of your configuration and merge any local customizations into the new release configuration as needed.

## First-time setup

- FivePD uses SQLite by default. No separate database server, database name setup, username, or password is required.
- On first startup, FivePD automatically creates `fivepd.db` in the resource folder, applies the schema, and seeds the default department when needed.
- Keep the resource folder writable so FivePD can create and update the database file.
- Back up `fivepd.db` before updating or moving your server. Keep it with the resource so your departments and records remain available.
- Once in game, open the MDT, select a department, and join it. Use the dispatch/status menu to set yourself 10-8.

### Database configuration

The shipped `Config/general.yaml` defaults to SQLite:

```yaml
Database:
  Type: sqlite
  Name: fivepd
```

FivePD automatically creates `fivepd.db` in the FivePD resource folder. You do not need MySQL/MariaDB running or need to edit database credentials. The resource folder must be writable, and you should back up `fivepd.db` before updates. MySQL and MariaDB remain optional alternatives for server owners who specifically want an external database.

