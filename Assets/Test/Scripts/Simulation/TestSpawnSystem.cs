using Photon.Deterministic;
using UnityEngine.Scripting;

namespace Quantum
{
    [Preserve]
    public unsafe class TestSpawnSystem : SystemSignalsOnly, ISignalOnPlayerAdded
    {
        public void OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
        {
            {
                RuntimePlayer data = f.GetPlayerData(player);

                // resolve the reference to the avatar prototype.
                var entityPrototypAsset = f.FindAsset<EntityPrototype>(data.PlayerAvatar);

                // Create a new entity for the player based on the prototype.
                var shipEntity = f.Create(entityPrototypAsset);

                if (f.Unsafe.TryGetPointer<MyPlayer>(shipEntity, out var myPlayer))
                {
                    FP min = 0;
                    FP max = 1;

                    // 2) 서버 RNG로 색상 결정
                    var r = f.RNG->Next(min, max);
                    var g = f.RNG->Next(min, max);
                    var b = f.RNG->Next(min, max);

                    myPlayer->color = new FPVector3(r, g, b);
                }

                // Create a PlayerLink component. Initialize it with the player. Add the component to the player entity.
                f.Add(shipEntity, new PlayerLink { PlayerRef = player });
            }
        }
    }
}