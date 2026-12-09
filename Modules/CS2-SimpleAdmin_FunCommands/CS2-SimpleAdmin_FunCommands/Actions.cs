using System.Globalization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Logging;

namespace CS2_SimpleAdmin_FunCommands;

public partial class CS2_SimpleAdmin_FunCommands
{
    private void God(CCSPlayerController? caller, CCSPlayerController player)
    {
        if (!caller.CanTarget(player)) return;

        var callerName = caller?.PlayerName ?? "Console";

        // Toggle god mode for the player (like in main plugin)
        if (!GodPlayers.Add(player.Slot))
        {
            GodPlayers.Remove(player.Slot);
        }

        // Show admin activity using module's own localizer with per-player language support
        var activityArgs = new object[] { "CALLER", player.PlayerName };
        if (caller == null || !_sharedApi!.IsAdminSilent(caller))
        {
            if (Localizer != null)
            {
                _sharedApi!.ShowAdminActivityLocalized(Localizer, "fun_admin_god_message", callerName, false,
                    activityArgs);
            }
            else
            {
                _sharedApi!.ShowAdminActivity("fun_admin_god_message", callerName, false, activityArgs);
            }
        }

        // Log command using API
        _sharedApi!.LogCommand(caller,
            $"css_god {(string.IsNullOrEmpty(player.PlayerName) ? player.SteamID.ToString() : player.PlayerName)}");
    }

    private void NoClip(CCSPlayerController? caller, CCSPlayerController player)
    {
        if (!player.IsValid) return;
        if (!caller.CanTarget(player)) return;

        var callerName = caller?.PlayerName ?? "Console";

        // Toggle no-clip mode using PlayerExtensions
        player.Pawn.Value?.ToggleNoclip();

        // Show admin activity using module's own localizer with per-player language support
        var activityArgs = new object[] { "CALLER", player.PlayerName };
        if (caller == null || !_sharedApi!.IsAdminSilent(caller))
        {
            if (Localizer != null)
            {
                _sharedApi!.ShowAdminActivityLocalized(Localizer, "fun_admin_noclip_message", callerName, false,
                    activityArgs);
            }
            else
            {
                _sharedApi!.ShowAdminActivity("fun_admin_noclip_message", callerName, false, activityArgs);
            }
        }

        // Log command using API
        _sharedApi!.LogCommand(caller,
            $"css_noclip {(string.IsNullOrEmpty(player.PlayerName) ? player.SteamID.ToString() : player.PlayerName)}");
    }

    private void Freeze(CCSPlayerController? caller, CCSPlayerController player, int time)
    {
        if (!player.IsValid) return;
        if (!caller.CanTarget(player)) return;

        var callerName = caller?.PlayerName ?? "Console";

        // Freeze player using PlayerExtensions
        player.Pawn.Value?.Freeze();

        // Show admin activity using module's own localizer with per-player language support
        var activityArgs = new object[] { "CALLER", player.PlayerName };
        if (caller == null || !_sharedApi!.IsAdminSilent(caller))
        {
            if (Localizer != null)
            {
                _sharedApi!.ShowAdminActivityLocalized(Localizer, "fun_admin_freeze_message", callerName, false,
                    activityArgs);
            }
            else
            {
                _sharedApi!.ShowAdminActivity("fun_admin_freeze_message", callerName, false, activityArgs);
            }
        }

        // Auto-unfreeze after duration
        if (time > 0)
        {
            // Capture slot + SteamID, never the controller: the player can disconnect before
            // the timer fires, and the wrapper would then point at freed memory.
            var slot = player.Slot;
            var steamId64 = player.SteamID;
            AddTimer(time, () =>
                {
                    var target = Utilities.GetPlayerFromSlot(slot);
                    if (target is not { IsValid: true } || target.SteamID != steamId64) return;
                    target.Pawn.Value?.Unfreeze();
                },
                CounterStrikeSharp.API.Modules.Timers.TimerFlags.STOP_ON_MAPCHANGE);
        }

        // Log command using API
        _sharedApi!.LogCommand(caller,
            $"css_freeze {(string.IsNullOrEmpty(player.PlayerName) ? player.SteamID.ToString() : player.PlayerName)} {time}");
    }

    private void Unfreeze(CCSPlayerController? caller, CCSPlayerController player)
    {
        if (!player.IsValid) return;
        if (!caller.CanTarget(player)) return;

        var callerName = caller?.PlayerName ?? "Console";

        // Unfreeze player using PlayerExtensions
        player.Pawn.Value?.Unfreeze();

        // Show admin activity using module's own localizer with per-player language support
        var activityArgs = new object[] { "CALLER", player.PlayerName };
        if (caller == null || !_sharedApi!.IsAdminSilent(caller))
        {
            if (Localizer != null)
            {
                _sharedApi!.ShowAdminActivityLocalized(Localizer, "fun_admin_unfreeze_message", callerName, false,
                    activityArgs);
            }
            else
            {
                _sharedApi!.ShowAdminActivity("fun_admin_unfreeze_message", callerName, false, activityArgs);
            }
        }

        // Log command using API
        _sharedApi!.LogCommand(caller,
            $"css_unfreeze {(string.IsNullOrEmpty(player.PlayerName) ? player.SteamID.ToString() : player.PlayerName)}");
    }

    private static bool CanRespawn(CCSPlayerController player)
    {
        return player is { IsValid: true, Connected: PlayerConnectedState.Connected }
               && player.Team is CsTeam.Terrorist or CsTeam.CounterTerrorist
               && player.PlayerPawn?.Value is { IsValid: true };
    }

    private static bool IsPawnAlive(CCSPlayerController player)
    {
        return player.PlayerPawn?.Value is { IsValid: true } pawn && pawn.LifeState == (byte)LifeState_t.LIFE_ALIVE;
    }

    private static void RespawnAndTeleport(CCSPlayerController player, CS2_SimpleAdminApi.DiePosition? diePosition)
    {
        player.Respawn();

        // Re-read the pawn after the respawn instead of reusing a pre-spawn reference.
        if (diePosition != null && player.PlayerPawn?.Value is { IsValid: true } pawn)
            pawn.Teleport(diePosition.Position, diePosition.Angle);
    }

    /// <summary>
    /// Respawns a player and teleports them to their last death position if available.
    /// This demonstrates using the GetPlayerInfo API to access player data.
    /// </summary>
    private void Respawn(CCSPlayerController? caller, CCSPlayerController player)
    {
        if (!player.IsValid) return;
        if (!caller.CanTarget(player)) return;

        // Guard: only T/CT can respawn. Calling Respawn() on a spectator/unassigned
        // player (or one whose pawn handle is dead) crashes the server.
        if (player.Team is not (CsTeam.Terrorist or CsTeam.CounterTerrorist)) return;
        if (player.PlayerPawn?.Value == null || !player.PlayerPawn.IsValid) return;
        if (player.Connected != PlayerConnectedState.Connected) return;

        var callerName = caller?.PlayerName ?? "Console";

        // Death position from the API. A position recorded while the pawn was gone is stored as
        // (0,0,0); teleporting there drops the player at the world origin, so treat it as unknown.
        CS2_SimpleAdminApi.DiePosition? diePosition = null;
        if (_sharedApi != null && player.UserId.HasValue)
        {
            try
            {
                diePosition = _sharedApi.GetPlayerInfo(player)?.DiePosition;
                if (diePosition != null && diePosition.Position is { X: 0, Y: 0, Z: 0 })
                    diePosition = null;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Failed to get player info for respawn: {ex.Message}");
            }
        }

        RespawnAndTeleport(player, diePosition);

        // Respawn() can silently do nothing. Check shortly after, retry once, and log when the
        // player is still dead so a "respawned" message without a respawn leaves a trace.
        var targetName = player.PlayerName;
        AddTimer(0.1f, () =>
        {
            if (!CanRespawn(player) || IsPawnAlive(player)) return;

            RespawnAndTeleport(player, diePosition);

            AddTimer(0.1f, () =>
            {
                if (!CanRespawn(player) || IsPawnAlive(player)) return;
                Logger.LogWarning("css_respawn: {Target} is still dead after two respawn attempts (team {Team})",
                    targetName, player.Team);
            });
        });

        // Show admin activity using module's own localizer with per-player language support
        var activityArgs = new object[] { "CALLER", player.PlayerName };
        if (caller == null || !_sharedApi!.IsAdminSilent(caller))
        {
            if (Localizer != null)
            {
                _sharedApi!.ShowAdminActivityLocalized(Localizer, "fun_admin_respawn_message", callerName, false,
                    activityArgs);
            }
            else
            {
                _sharedApi!.ShowAdminActivity("fun_admin_respawn_message", callerName, false, activityArgs);
            }
        }

        // Log command using API
        _sharedApi!.LogCommand(caller,
            $"css_respawn {(string.IsNullOrEmpty(player.PlayerName) ? player.SteamID.ToString() : player.PlayerName)}");
    }

    /// <summary>
    /// Resizes a player's model to the specified scale.
    /// </summary>
    private void Resize(CCSPlayerController? caller, CCSPlayerController player, float size)
    {
        if (!player.IsValid) return;
        if (!caller.CanTarget(player)) return;

        var callerName = caller?.PlayerName ?? "Console";

        // Resize the player
        var sceneNode = player.PlayerPawn.Value!.CBodyComponent?.SceneNode;
        if (sceneNode != null)
        {
            sceneNode.GetSkeletonInstance().Scale = size;
            player.PlayerPawn.Value.AcceptInput("SetScale", null, null, size.ToString(CultureInfo.InvariantCulture));

            Server.NextWorldUpdate(() =>
            {
                Utilities.SetStateChanged(player.PlayerPawn.Value, "CBaseEntity", "m_CBodyComponent");
            });
        }

        // Show admin activity using module's own localizer with per-player language support
        var activityArgs = new object[] { "CALLER", player.PlayerName, size.ToString(CultureInfo.InvariantCulture) };
        if (caller == null || !_sharedApi!.IsAdminSilent(caller))
        {
            if (Localizer != null)
            {
                _sharedApi!.ShowAdminActivityLocalized(Localizer, "fun_admin_resize_message", callerName, false,
                    activityArgs);
            }
            else
            {
                _sharedApi!.ShowAdminActivity("fun_admin_resize_message", callerName, false, activityArgs);
            }
        }

        // Log command using API
        _sharedApi!.LogCommand(caller,
            $"css_resize {(string.IsNullOrEmpty(player.PlayerName) ? player.SteamID.ToString() : player.PlayerName)} {size}");
    }
}