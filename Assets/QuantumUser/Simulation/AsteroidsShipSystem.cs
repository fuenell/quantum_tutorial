using Photon.Deterministic;
using UnityEngine.Scripting;

namespace Quantum.Asteroids
{
    [Preserve]  // 빌드 시 무조건 포함
                // unsafe는 포인터를 사용하기 위해
    public unsafe class AsteroidsShipSystem : SystemMainThreadFilter<AsteroidsShipSystem.Filter>, ISignalOnCollisionAsteroidHitShip
    {
        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PhysicsBody2D* Body;
            public AsteroidsShip* AsteroidsShip;    // 구분용 빈 껍데기, '태그'라고 부름
        }

        // 메인 스레드가 관리하는 유닛 중 Filter에 해당하는 컴포넌트가 있는 오브젝트만 여기로 들어온다
        public override void Update(Frame f, ref Filter filter)
        {
            Input* input = default;

            // 포인터를 쓰지 않고 컴포넌트 가져오기, 대신 수정이 불가능 (왜 포인터만 수정이 가능하지?)
            //PlayerLink p = f.Get<PlayerLink>(filter.Entity);

            // TryGetPointer는 O(1) 시간 복잡도를 가진다. 희소집합 ECS 아키텍쳐를 가지고 있어서 가능하다)
            if (f.Unsafe.TryGetPointer(filter.Entity, out PlayerLink* playerLink))
            {
                // 유닛의 PlayerRef 의 입력을 가져온다
                input = f.GetPlayerInput(playerLink->PlayerRef);
            }

            UpdateShipMovement(f, ref filter, input);
            UpdateShipFire(f, ref filter, input);
        }

        private void UpdateShipMovement(Frame f, ref Filter filter, Input* input)
        {
            var config = f.FindAsset(filter.AsteroidsShip->ShipConfig);
            FP shipAcceleration = config.ShipAceleration;
            FP turnSpeed = config.ShipTurnSpeed;

            //// float 대신 FP를 사용해서 부동소수점 오차 방지 => 결정론적 시스템 유지
            //FP shipAcceleration = 7;
            //FP turnSpeed = 8;

            if (input->Up)
            {
                filter.Body->AddForce(filter.Transform->Up * shipAcceleration);
            }

            if (input->Left)
            {
                filter.Body->AddTorque(turnSpeed);
            }

            if (input->Right)
            {
                filter.Body->AddTorque(-turnSpeed);
            }

            filter.Body->AngularVelocity = FPMath.Clamp(filter.Body->AngularVelocity, -turnSpeed, turnSpeed);
        }

        private void UpdateShipFire(Frame f, ref Filter filter, Input* input)
        {
            var config = f.FindAsset(filter.AsteroidsShip->ShipConfig);

            if (input->Fire && filter.AsteroidsShip->FireInterval <= 0)
            {
                filter.AsteroidsShip->FireInterval = config.FireInterval;

                var relativeOffset = FPVector2.Up * config.ShotOffset;
                var spawnPosition = filter.Transform->TransformPoint(relativeOffset);
                f.Signals.AsteroidsShipShoot(filter.Entity, spawnPosition, config.ProjectilePrototype);
            }
            else
            {
                filter.AsteroidsShip->FireInterval -= f.DeltaTime;
            }
        }

        public void OnCollisionAsteroidHitShip(Frame frame, CollisionInfo2D info, AsteroidsShip* ship, AsteroidsAsteroid* asteroid)
        {
            frame.Destroy(info.Entity);
        }
    }
}