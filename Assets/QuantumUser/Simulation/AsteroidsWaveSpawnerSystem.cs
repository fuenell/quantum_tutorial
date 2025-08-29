using Photon.Deterministic;
using UnityEngine.Scripting;

namespace Quantum.Asteroids
{
    [Preserve]
    public unsafe class AsteroidsWaveSpawnerSystem : SystemSignalsOnly, ISignalSpawnAsteroid, ISignalOnComponentRemoved<AsteroidsAsteroid>
    {
        // ECS 구조에서 System에 스테이트(변수)를 선언하면 안된다 / 글로벌 or 싱글톤으로 선언해줘야 됨
        //private int count;

        public override void OnInit(Frame f)
        {
            SpawnAsteroidWave(f);
        }

        private void SpawnAsteroidWave(Frame f)
        {
            AsteroidsGameConfig config = f.FindAsset(f.RuntimeConfig.GameConfig);
            for (int i = 0; i < f.Global->AsteroidsWaveCount + config.InitialAsteroidsCount; i++)
            {
                SpawnAsteroid(f, config.AsteroidPrototype, EntityRef.None);
            }

            f.Global->AsteroidsWaveCount++;
        }

        // 소행성 스폰
        public void SpawnAsteroid(Frame f, AssetRef<EntityPrototype> childPrototype, EntityRef parent)
        {
            AsteroidsGameConfig config = f.FindAsset(f.RuntimeConfig.GameConfig);
            EntityRef asteroid = f.Create(childPrototype);
            Transform2D* asteroidTransform = f.Unsafe.GetPointer<Transform2D>(asteroid);

            // 부모가 없으면 랜덤한 위치에 생성
            if (parent == EntityRef.None)
            {
                asteroidTransform->Position = GetRandomEdgePointOnCircle(f, config.AsteroidSpawnDistanceToCenter);
            }
            // 부모가 있으면 그 위치에서 쪼개짐
            else
            {
                asteroidTransform->Position = f.Get<Transform2D>(parent).Position;
            }
            asteroidTransform->Rotation = GetRandomRotation(f);

            if (f.Unsafe.TryGetPointer<PhysicsBody2D>(asteroid, out var body))
            {
                body->Velocity = asteroidTransform->Up * config.AsteroidInitialSpeed;
                body->AddTorque(f.RNG->Next(config.AsteroidInitialTorqueMin, config.AsteroidInitialTorqueMax));
            }
        }

        public static FP GetRandomRotation(Frame f)
        {
            // RNG로 어떤 컴퓨터에서든 같은 값을 랜덤으로 얻어냄
            return f.RNG->Next(0, 360);
        }

        public static FPVector2 GetRandomEdgePointOnCircle(Frame f, FP radius)
        {
            return FPVector2.Rotate(FPVector2.Up * radius, f.RNG->Next() * FP.PiTimes2);
        }

        // ISignalOnComponentRemoved<AsteroidsAsteroid> 때문에 AsteroidsAsteroid 가 파괴되면 호출됨
        public void OnRemoved(Frame frame, EntityRef entity, AsteroidsAsteroid* component)
        {
            if (frame.ComponentCount<AsteroidsAsteroid>() <= 1)
            {
                SpawnAsteroidWave(frame);
            }
        }
    }
}