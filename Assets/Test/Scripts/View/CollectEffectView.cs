using UnityEngine;

namespace Quantum
{
    public class CollectEffectView : MonoBehaviour
    {
        // 미리 연결된 ParticleSystem
        private ParticleSystem _ps;

        private void Awake()
        {

            // 뷰가 처음 생성될 때 한 번만 호출되어, ParticleSystem 컴포넌트를 캐시합니다.
            _ps = GetComponent<ParticleSystem>();

            // 시뮬레이션에서 EventOnCollected 발생 시 OnCollected 메서드를 호출하도록 구독합니다.
            QuantumEvent.Subscribe<EventOnCollected>(this, OnCollected);
        }

        //public override void OnInitialize()
        //{
        //    // 뷰가 처음 생성될 때 한 번만 호출되어, ParticleSystem 컴포넌트를 캐시합니다.
        //    _ps = GetComponent<ParticleSystem>();

        //    // 시뮬레이션에서 EventOnCollected 발생 시 OnCollected 메서드를 호출하도록 구독합니다.
        //    QuantumEvent.Subscribe<EventOnCollected>(this, OnCollected);
        //}

        // EventOnCollected 이벤트 핸들러
        private void OnCollected(EventOnCollected e)
        {
            // 해당 엔티티가 이 뷰에 연결된 엔티티인지 확인
            // 파티클 재생
            _ps.Stop();
            _ps.Play();
        }
    }
}
