# Changelog

Notable changes for server admins. Internal refactors, CI and build tweaks are left out.

Releases are tagged `vX.Y.Z` (older releases used `build-X.Y.Z`).

## [1.9.14] - 2026-12-27

### Changed

- fix(db): make migration 018 apply on SQLite and MySQL

## [1.9.13] - 2026-12-09

### Changed

- fix(funcommands): verify css_respawn and retry when the player stays dead

## [1.9.12] - 2026-12-02

### Changed

- fix(players): reload mutes on SQLite and guard join notify against left players

## [1.9.11] - 2026-11-30

### Changed

- fix database

## [1.9.10] - 2026-11-27

### Changed

- fix(comms): lift gags, mutes and silences on online players

## [1.9.9] - 2026-11-25

### Changed

- fix(comms): keep mutes, gags and silences after a map change
- fix(sqlite): retry and report when the database file cannot be opened
- fix(admins): keep permissions for admins that share a name
- fix(admins): retry loading the server id after a failed start
- fix(funcommands): unfreeze a frozen player picked again in the freeze menu
- fix(commands): register commands on load instead of from a timer
- fix(comms): stop gagged players from chatting with a ! prefix
- fix(players): drop per-player state left behind after a disconnect
- fix: correct usage text for css_addsilence and css_unmute
- fix(lang): add missing zh-Hans chat block message

## [1.9.8] - 2026-11-11

### Security
- MySQL: updated MySqlConnector to 2.6.2. Older versions could send the database password before checking the server's TLS certificate ([GHSA-473q-m89c-ghf8](https://github.com/advisories/GHSA-473q-m89c-ghf8)).

## [1.9.7] - 2026-11-11

### Added
- Documentation for the plugin at https://simpleadmin.miksen.me.

### Changed
- A penalty time that cannot be read (`5x`, or a reason where the time should be) is refused with "Invalid time" instead of becoming permanent. Write `css_warn #4 0 Spamming`, not `css_warn #4 Spamming`.
- From the server console, `css_ban`, `css_gag`, `css_mute` and `css_silence` need a time.
- `css_unban` replies with how many bans were lifted, or that no active ban matched.
- `css_unwarn` also accepts the name or IP of a player on the server, and replies whether a warning was lifted.
- MySQL: the database gets the missing indexes from migration 016 (new migration 018). Nothing to do; it runs on start.
- Removed `EnableMetrics` (the upstream metrics service is gone) and the unused `DiscordAssociatedAccountsSettings`. Old configs that still contain them load fine.

### Fixed
- `css_adminvoice muteAll` and `unmuteAll` did nothing; they now work and stay in effect.
- `css_who` from the server console failed.
- An invalid Discord embed `Color` stopped the embed from being sent; it now logs a warning and uses white.
- Fun Commands: a server crash when a player left while frozen with a time, or with changed speed or gravity.
- Fun Commands: `css_give` also takes names like `weapon_ak47`.

## [1.9.6] - 2026-11-08

### Fixed
- Module commands keep working after a module is reloaded.
- `css_speed 1` now resets player speed correctly.

## [1.9.5] - 2026-10-27

### Changed

- Update check and the "outdated" console warning point at `github.com/mrc4tt/CS2-SimpleAdmin`.

## [1.9.4] - 2026-10-24

### Fixed
- The admin notice on player connect always showed 0 bans, gags, mutes and silences. It now shows the player's real penalty history.

## [1.9.3] - 2026-10-22

### Fixed
- Handle SDR/P2P players without IP (show as "SDR relay")

## [1.9.2] - 2026-10-09

### Fixed
- SourceTV is no longer ban-checked or saved as a player on join.
- Every join was ban-checked, IP-saved and logged twice; now once.
- Unauthenticated players (SteamID still 0) no longer get an IP/player record written.
- The per-join `[BAN CHECK]` log line is now Debug level.

## [1.9.1] - 2026-10-07

### Fixed
- `no such table: sa_renames` after updating only `CS2-SimpleAdmin.dll`. Migrations are now embedded in the DLL, so DLL-only updates still apply them.
- A missing `sa_renames` table is recreated even if the migration was already recorded.

## [1.9.0] - 2026-10-03

### Added
- `css_history <#userid|name|steamid64> [bans|gags|mutes|silences|warns]` (`@css/kick`, alias `css_penaltyhistory`): full penalty history with status, duration, admin, reason and who lifted it. Works for offline players by SteamID64. Also under Players > History in the admin menu.
- Renames from `css_prename` are stored in the database (`sa_renames`) and survive restarts and reconnects.

### Fixed
- Unbans take effect immediately instead of after the ~60s cache refresh. SQLite unbans and expiries are now picked up by the cache.
- Admin loading no longer relies on a fixed 3s startup delay, and concurrent reloads can't race. A database error no longer wipes `admins.json`.
- `css_say` shows the admin name (`sa_adminsay_prefix` takes `{1}`).
- `css_penalties <player>` shows the target's penalties instead of the caller's.
- `css_rename` works for silent admins.
- `css_slay` and the slay menus ignore dead/spectator targets (could crash the server).

## [1.8.3] - 2026-07-18

### Added
- `wasdmenu` MenuType (`wasd`/`dynamic` kept as aliases).

### Fixed
- A player's WasdMenu choice is honored instead of being downgraded to the center HTML menu.
- Player-target menus (Kick/Ban/Slay/...) were empty after `css_plugins restart`.
- Plugins Manager menu title, and it now has a back button.
- `css_respawn` on a spectator/unassigned player crashed the server.
