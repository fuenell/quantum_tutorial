using Photon.Deterministic;
using UnityEngine.Scripting;

namespace Quantum.Asteroids
{
    [Preserve]
    public unsafe class AsteroidsProjectileSystem : SystemMainThreadFilter<AsteroidsProjectileSystem.Filter>, ISignalAsteroidsShipShoot, ISignalOnCollisionProjectileHitShip, ISignalOnCollisionProjectileHitAsteroid
    {
        public struct Filter
        {
            public EntityRef Entity;
            public AsteroidsProjectile* Projectile;
        }

        public override void Update(Frame frame, ref Filter filter)
        {
            filter.Projectile->TTL -= frame.DeltaTime;
            if (filter.Projectile->TTL <= 0)
            {
                frame.Destroy(filter.Entity);
            }
        }

        // 발사체 생성
        public void AsteroidsShipShoot(Frame f, EntityRef owner, FPVector2 spawnPosition, AssetRef<EntityPrototype> projectilePrototype)
        {
            // 엔티티(오브젝트) 생성
            EntityRef projectileEntity = f.Create(projectilePrototype);
            Transform2D* projectileTransform = f.Unsafe.GetPointer<Transform2D>(projectileEntity);
            Transform2D* ownerTransform = f.Unsafe.GetPointer<Transform2D>(owner);

            // 위치 설정
            projectileTransform->Rotation = ownerTransform->Rotation;
            projectileTransform->Position = spawnPosition;

            // 엔티티의 컴포넌트 설정
            AsteroidsProjectile* projectile = f.Unsafe.GetPointer<AsteroidsProjectile>(projectileEntity);
            var config = f.FindAsset(projectile->ProjectileConfig);
            projectile->TTL = config.ProjectileTTL;
            projectile->Owner = owner;

            PhysicsBody2D* body = f.Unsafe.GetPointer<PhysicsBody2D>(projectileEntity);
            body->Velocity = ownerTransform->Up * config.ProjectileInitialSpeed;
        }

        // 총알 -> 운석 둘다 삭제
        public void OnCollisionProjectileHitAsteroid(Frame frame, CollisionInfo2D info, AsteroidsProjectile* projectile, AsteroidsAsteroid* asteroid)
        {
            if (asteroid->ChildAsteroid != null)
            {
                frame.Signals.SpawnAsteroid(asteroid->ChildAsteroid, info.Other);
                frame.Signals.SpawnAsteroid(asteroid->ChildAsteroid, info.Other);
            }

            frame.Destroy(info.Entity);
            frame.Destroy(info.Other);
        }

        // 내 총알은 무시
        public void OnCollisionProjectileHitShip(Frame frame, CollisionInfo2D info, AsteroidsProjectile* projectile, AsteroidsShip* ship)
        {
            if (projectile->Owner == info.Other)
            {
                info.IgnoreCollision = true;
                return;
            }

            frame.Destroy(info.Entity);
        }
    }
}