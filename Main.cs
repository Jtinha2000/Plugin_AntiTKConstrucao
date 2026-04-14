using Microsoft.Win32;
using Rocket.API.Serialisation;
using Rocket.Core;
using Rocket.Core.Plugins;
using Rocket.Unturned;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Events;
using SDG.Unturned;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
namespace ZDG___AntiBarricadeTK
{
    public class Main : RocketPlugin<Configuration>
    {
        protected override void Load()
        {
            BarricadeManager.onDamageBarricadeRequested += BattleTracker_BarricadeManager_OnDamageRequested;
            StructureManager.onDamageStructureRequested += BattleTracker_StructureManager_OnDamageRequested;
            DamageTool.damagePlayerRequested += DamageTool_damagePlayerRequested;
        }
        protected override void Unload()
        {
            DamageTool.damagePlayerRequested -= DamageTool_damagePlayerRequested;
            BarricadeManager.onDamageBarricadeRequested -= BattleTracker_BarricadeManager_OnDamageRequested;
            StructureManager.onDamageStructureRequested -= BattleTracker_StructureManager_OnDamageRequested;
        }
        public void DamageTool_damagePlayerRequested(ref DamagePlayerParameters parameters, ref bool shouldAllow)
        {
            Player Killer = PlayerTool.getPlayer(parameters.killer);
            InteractableVehicle Vehicle = parameters.player.movement.getVehicle();
            if (Killer == null || Vehicle == null || parameters.cause != EDeathCause.GUN || Vehicle.asset.engine != EEngine.PLANE || Configuration.Instance.WhitelistedWeapons.Contains(Killer.equipment.itemID))
                return;

            parameters.damage = 0;
            shouldAllow = false;
        }
        public void BattleTracker_StructureManager_OnDamageRequested(CSteamID instigatorSteamID, Transform structureTransform, ref ushort pendingTotalDamage, ref bool shouldAllow, EDamageOrigin damageOrigin)
        {
            Player Player = PlayerTool.getPlayer(instigatorSteamID);
            if (Player == null)
                return;
            StructureDrop Drop = StructureManager.FindStructureByRootTransform(structureTransform);
            if (damageOrigin == EDamageOrigin.Charge_Self_Destruct)
                return;
            if (Drop.GetServersideData().owner == Player.channel.owner.playerID.steamID.m_SteamID || (Drop.GetServersideData().group != 0 && Drop.GetServersideData().group == Player.quests.groupID.m_SteamID))
                pendingTotalDamage = 0;
        }
        public void BattleTracker_BarricadeManager_OnDamageRequested(CSteamID instigatorSteamID, Transform barricadeTransform, ref ushort pendingTotalDamage, ref bool shouldAllow, EDamageOrigin damageOrigin)
        {
            Player Player = PlayerTool.getPlayer(instigatorSteamID);
            if (Player == null)
                return;
            BarricadeDrop Drop = BarricadeManager.FindBarricadeByRootTransform(barricadeTransform);
            if (damageOrigin == EDamageOrigin.Charge_Self_Destruct)
                return;
            if (Drop.GetServersideData().owner == Player.channel.owner.playerID.steamID.m_SteamID || (Drop.GetServersideData().group != 0 && Drop.GetServersideData().group == Player.quests.groupID.m_SteamID))
                pendingTotalDamage = 0;
        }
    }
}
