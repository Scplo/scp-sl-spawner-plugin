using System;
using System.Collections.Generic;
using System.Linq;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using MapGeneration;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace SpawnerPlugin
{
    public class SpawnerPlugin : Plugin<Config>
    {
        public override string Name => "SpawnerPlugin";
        public override string Description => "Spawns Coins and SCP-500 around the map at round start.";
        public override string Author => "YourName";
        public override Version Version => new Version(1, 0, 0);
        public override Version RequiredApiVersion => new Version(1, 0, 0);

        private readonly System.Random _rng = new System.Random();

        public override void Enable()
        {
            ServerEvents.RoundStarted += OnRoundStarted;
            Logger.Info("SpawnerPlugin enabled!");
        }

        public override void Disable()
        {
            ServerEvents.RoundStarted -= OnRoundStarted;
            Logger.Info("SpawnerPlugin disabled!");
        }

        private void OnRoundStarted()
        {
            List<Room> validRooms = Room.List
                .Where(r => r != null && r.Name != RoomName.Pocket && r.Name != RoomName.Unnamed)
                .ToList();

            if (validRooms.Count == 0)
                return;

            SpawnItems(ItemType.Coin, Config.CoinCount, validRooms);
            SpawnItems(ItemType.SCP500, Config.Scp500Count, validRooms);
        }

        private void SpawnItems(ItemType itemType, int amount, List<Room> rooms)
        {
            for (int i = 0; i < amount; i++)
            {
                Room randomRoom = rooms[_rng.Next(rooms.Count)];
                
                Vector3 offset = new Vector3(
                    (float)(_rng.NextDouble() * 2.0 - 1.0),
                    1.0f,
                    (float)(_rng.NextDouble() * 2.0 - 1.0)
                );

                Vector3 spawnPos = randomRoom.Position + offset;
                Pickup.Create(itemType, spawnPos, Quaternion.identity)?.Spawn();
            }
        }
    }
}
