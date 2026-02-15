using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

[assembly: InternalsVisibleTo("DeathHomeSetter.Tests")]

namespace DeathHomeSetter
{
    public class DeathHomeSetterMod : ModSystem
    {
        private ICoreServerAPI? sapi;
        private ModSystem? teleportMod;
        private FieldInfo? playerHomesField;
        private MethodInfo? saveHomesMethod;
        private bool initialized = false;

        public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;

        public override void StartServerSide(ICoreServerAPI api)
        {
            sapi = api;

            // Hook into entity death event
            api.Event.OnEntityDeath += OnEntityDeath;

            // Try to find TeleportMod (MultiHomeTP) after all mods are loaded
            api.Event.ServerRunPhase(EnumServerRunPhase.GameReady, InitializeTeleportModAccess);

            api.Logger.Notification("[DeathHomeSetter] Mod loaded - will set 'death' home on player death");
        }

        private void InitializeTeleportModAccess()
        {
            if (sapi == null) return;

            try
            {
                // Find the TeleportMod ModSystem by type name
                foreach (var modSystem in sapi.ModLoader.Systems)
                {
                    if (modSystem.GetType().Name == "TeleportMod")
                    {
                        teleportMod = modSystem;
                        break;
                    }
                }

                if (teleportMod == null)
                {
                    sapi.Logger.Warning("[DeathHomeSetter] Could not find TeleportMod (MultiHomeTP). Make sure MultiHomeTP is installed.");
                    return;
                }

                // Get the private playerHomes field
                playerHomesField = teleportMod.GetType().GetField("playerHomes", BindingFlags.NonPublic | BindingFlags.Instance);
                if (playerHomesField == null)
                {
                    sapi.Logger.Warning("[DeathHomeSetter] Could not find playerHomes field in TeleportMod.");
                    return;
                }

                // Get the private SaveHomes method
                saveHomesMethod = teleportMod.GetType().GetMethod("SaveHomes", BindingFlags.NonPublic | BindingFlags.Instance);
                if (saveHomesMethod == null)
                {
                    sapi.Logger.Warning("[DeathHomeSetter] Could not find SaveHomes method in TeleportMod.");
                    return;
                }

                initialized = true;
                sapi.Logger.Notification("[DeathHomeSetter] Successfully connected to MultiHomeTP!");
            }
            catch (Exception ex)
            {
                sapi.Logger.Error($"[DeathHomeSetter] Error initializing TeleportMod access: {ex.Message}");
            }
        }

        private void OnEntityDeath(Entity entity, DamageSource? damageSource)
        {
            if (!initialized || sapi == null) return;

            try
            {
                if (entity is EntityPlayer entityPlayer)
                {
                    var player = entityPlayer.Player as IServerPlayer;
                    if (player != null && entityPlayer.ServerPos != null)
                    {
                        SetDeathHome(player, entityPlayer.ServerPos.XYZ);
                    }
                }
            }
            catch (Exception ex)
            {
                sapi?.Logger.Error($"[DeathHomeSetter] Error in OnEntityDeath: {ex.Message}");
            }
        }

        private void SetDeathHome(IServerPlayer player, Vec3d deathPosition)
        {
            if (sapi == null || teleportMod == null || playerHomesField == null || saveHomesMethod == null)
            {
                return;
            }

            try
            {
                var playerHomes = playerHomesField.GetValue(teleportMod) as Dictionary<string, Dictionary<string, Vec3d>>;
                if (playerHomes == null)
                {
                    sapi.Logger.Warning("[DeathHomeSetter] Could not get playerHomes dictionary.");
                    return;
                }

                string playerUID = player.PlayerUID;
                SetOrCreateHome(playerHomes, playerUID, deathPosition);

                // Save the homes
                saveHomesMethod.Invoke(teleportMod, null);

                sapi.Logger.Notification($"[DeathHomeSetter] Set 'death' home for {player.PlayerName} at {deathPosition}");
                player.SendMessage(0, "Your death location has been saved. Use /home death to return.", EnumChatType.Notification);
            }
            catch (Exception ex)
            {
                sapi.Logger.Error($"[DeathHomeSetter] Error setting death home: {ex.Message}");
            }
        }

        internal static void SetOrCreateHome(
            Dictionary<string, Dictionary<string, Vec3d>> playerHomes,
            string playerUID,
            Vec3d deathPosition)
        {
            if (!playerHomes.ContainsKey(playerUID))
            {
                playerHomes[playerUID] = new Dictionary<string, Vec3d>();
            }

            playerHomes[playerUID]["death"] = deathPosition;
        }

        public override void Dispose()
        {
            if (sapi != null)
            {
                sapi.Event.OnEntityDeath -= OnEntityDeath;
            }
            base.Dispose();
        }
    }
}
