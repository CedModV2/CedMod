using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CedMod.Addons.QuerySystem;
using CedMod.Addons.QuerySystem.WS;
using HarmonyLib;
using LabApi.Features.Console;
using Mirror;
using Mirror.LiteNetLib4Mirror;
using Newtonsoft.Json;

namespace CedMod.Patches
{
    [HarmonyPatch(typeof(NetworkManager), nameof(NetworkManager.OnServerAuthenticated))]
    public static class ServerLoadPatch
    {
        public static bool Prefix(NetworkManager __instance, NetworkConnectionToClient conn)
        {
            if (!LiteNetLib4MirrorServer.Peers.TryGetValue(conn.connectionId, out var peer))
                return true;
            
            if (!CustomLiteNetLib4MirrorTransport.UserIds.TryGetValue(peer.EndPoint, out var userId))
            {
                Logger.Warn("Failed to find user id for " + peer.EndPoint);
            }

            Logger.Info("Testing....");
            if (QueryServerEvents.ResolveTask.TryGetValue(userId.UserId, out var resolvedTask))
            {
                Task.Run(async () =>
                {
                    Stopwatch watch = Stopwatch.StartNew();
                    while (watch.Elapsed.TotalSeconds < 10 && !resolvedTask.IsCompleted)
                    {
                        await Task.Delay(500);
                        ThreadDispatcher.ThreadDispatchQueue.Enqueue(() =>
                        {
                            ConnectedPopup.Show(conn, $"Awaiting CedMod Authentication... {watch.Elapsed.TotalSeconds:F0}/10s max");
                        });
                    }
                    
                    Logger.Info($"Testing.... {resolvedTask.Status.ToString()}");
                    
                    ThreadDispatcher.ThreadDispatchQueue.Enqueue(() =>
                    {
                        conn.isAuthenticated = true;
                        SceneMessage msg = new SceneMessage()
                        {
                            sceneName = NetworkManager.networkSceneName
                        };
                        conn.Send(msg);
                        
                        __instance.OnServerConnect(conn);
                        
                        //only remove if complete
                        if (resolvedTask.IsCompleted)
                            QueryServerEvents.ResolveTask.Remove(userId.UserId);
                    });
                });
                return false;
            }
            else
            {
                Logger.Warn($"Did not find pending cedmod task for {peer.EndPoint.ToString()}");
            }
            
            return true;
        } 
    }
}