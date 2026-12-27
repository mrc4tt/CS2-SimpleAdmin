-- Migration 018: the indexes migration 016 meant to add.
-- Diverges from the MySQL file: SQLite has no `ALTER TABLE ... ADD INDEX`, and SQLite's 016 already
-- created these indexes. Repeated here with IF NOT EXISTS so a database that somehow missed 016
-- still gets them. On every other database this is a no-op.

CREATE INDEX IF NOT EXISTS idx_players_ips_used_at ON sa_players_ips (used_at DESC);

CREATE INDEX IF NOT EXISTS idx_bans_steamid_status ON sa_bans (player_steamid, status);
CREATE INDEX IF NOT EXISTS idx_bans_ip_status ON sa_bans (player_ip, status);
CREATE INDEX IF NOT EXISTS idx_bans_status_ends ON sa_bans (status, ends);
CREATE INDEX IF NOT EXISTS idx_bans_server_status ON sa_bans (server_id, status, ends);
CREATE INDEX IF NOT EXISTS idx_bans_created ON sa_bans (created DESC);

CREATE INDEX IF NOT EXISTS idx_admins_steamid ON sa_admins (player_steamid);
CREATE INDEX IF NOT EXISTS idx_admins_server_ends ON sa_admins (server_id, ends);
CREATE INDEX IF NOT EXISTS idx_admins_ends ON sa_admins (ends);

CREATE INDEX IF NOT EXISTS idx_mutes_status_ends ON sa_mutes (status, ends);
CREATE INDEX IF NOT EXISTS idx_mutes_server_status ON sa_mutes (server_id, status, ends);
CREATE INDEX IF NOT EXISTS idx_mutes_created ON sa_mutes (created DESC);

CREATE INDEX IF NOT EXISTS idx_warns_steamid_status ON sa_warns (player_steamid, status);
CREATE INDEX IF NOT EXISTS idx_warns_status_ends ON sa_warns (status, ends);
CREATE INDEX IF NOT EXISTS idx_warns_server_status ON sa_warns (server_id, status, ends);

CREATE INDEX IF NOT EXISTS idx_servers_hostname ON sa_servers (hostname);
