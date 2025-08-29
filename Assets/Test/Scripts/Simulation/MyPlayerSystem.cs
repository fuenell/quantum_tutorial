using Photon.Deterministic;
using UnityEngine;
using UnityEngine.Scripting;

namespace Quantum
{
    [Preserve]  // 빌드 시 무조건 포함
                // unsafe는 포인터를 사용하기 위해
    public unsafe class MyPlayerSystem : SystemMainThreadFilter<MyPlayerSystem.Filter>, ISignalOnTriggerEnter2D, ISignalOnCollisionPlayerHitItem
    {
        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public MyPlayer* MyPlayer;
        }

        // 메인 스레드가 관리하는 유닛 중 Filter에 해당하는 컴포넌트가 있는 오브젝트만 여기로 들어온다
        public override void Update(Frame f, ref Filter filter)
        {
            Input* input = default;

            // TryGetPointer는 O(1) 시간 복잡도를 가진다. 희소집합 ECS 아키텍쳐를 가지고 있어서 가능하다)
            if (f.Unsafe.TryGetPointer(filter.Entity, out PlayerLink* playerLink))
            {
                // 유닛의 PlayerRef 의 입력을 가져온다
                input = f.GetPlayerInput(playerLink->PlayerRef);
            }

            UpdateShipMovement(f, ref filter, input);
        }

        private void UpdateShipMovement(Frame f, ref Filter filter, Input* input)
        {
            if (input->Right)
            {
                filter.Transform->Position += new FPVector2(10, 0) * f.DeltaTime;
            }
        }

        public void OnCollisionPlayerHitItem(Frame f, TriggerInfo2D info, MyPlayer* myPlayer, MyItem* myItem)
        {
            // 원래 처리 로직
            if (f.IsVerified)
            {
                if (f.Unsafe.TryGetPointer(info.Entity, out Transform2D* tr))
                {
                    Debug.Log($"Frame {f.Number}: 아이템 섭취");

                    tr->Position += new FPVector2(0, 1);

                    f.Events.OnCollected();
                }
            }

            //// 1) 아이템 Transform2D 가져오기
            //if (!f.Unsafe.TryGetPointer(info.Other, out Transform2D* itemTr))
            //{
            //    return;
            //}

            //// 2) 에셋 레퍼런스로부터 EntityPrototype 조회
            //var prototype = f.FindAsset<EntityPrototype>(CollectEffectPrototype.Id);

            //// 3) 새 이펙트 엔티티 생성
            //var effectEntity = f.Create(prototype);

            //// 4) Transform2D 컴포넌트가 있으면 위치 세팅
            //if (f.Unsafe.TryGetPointer(effectEntity, out Transform2D* effectTr))
            //{
            //    effectTr->Position = itemTr->Position;  // Z축은 Prototype 쪽에서 설정
            //}

            //// 5) 기존 아이템 삭제
            //if (f.Unsafe.TryGetPointer<PhysicsCollider2D>(info.Other, out var collider))
            //{
            //    collider->Enabled = false;
            //}
            //f.Destroy(info.Other);

            // (원하면) 플레이어 HP 추가 등 처리
            // myPlayer->AddHP();
        }


        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            // 1) MyItem Collider 포인터 얻기
            if (!f.Unsafe.TryGetPointer<MyItem>(info.Other, out var item) ||
                !f.Unsafe.TryGetPointer<PhysicsCollider2D>(info.Other, out var collider))
            {
                return;
            }

            // 2) 이미 수집 처리된 트리거면 무시
            if (!collider->Enabled)
                return;

            // 3) 플레이어인지 확인
            if (!f.Unsafe.TryGetPointer<MyPlayer>(info.Entity, out var player))
                return;

            // 4) 수집 시그널 발행
            f.Signals.OnCollisionPlayerHitItem(info, player, item);

            // 5) Collider 비활성화 & 아이템 삭제
            collider->Enabled = false;
            f.Destroy(info.Other);
        }

    }
}