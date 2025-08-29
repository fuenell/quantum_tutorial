using Photon.Deterministic;
using UnityEngine;

namespace Quantum.Asteroids
{
    public class AsteroidsInput : MonoBehaviour
    {
        private DispatcherSubscription _subscription;

        private void OnEnable()
        {
            // 삭제 시 자동해지되나 오브젝트를 껐다 켜면 2번 등록된다 - OnDisable 에서 해지 권장
            _subscription = QuantumCallback.Subscribe(this, (CallbackPollInput callback) => PollInput(callback));

            //_subscription = QuantumCallback.Subscribe<CallbackPollInput>(this, PollInput);    // 도 가능
        }

        private void OnDisable()
        {
            QuantumCallback.Unsubscribe(ref _subscription);
        }

        public void PollInput(CallbackPollInput callback)
        {
            Quantum.Input i = new Quantum.Input();

            // Note: Use GetKey() instead of GetKeyDown/Up. Quantum calculates up/down internally.
            i.Left = UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow);
            i.Right = UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow);
            i.Up = UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow);
            i.Fire = UnityEngine.Input.GetKey(KeyCode.Space);

            // Repeatable 은 입력 예측 기본값을 이전 프레임에 입력 받은 값으로 처리하겠다 선언
            callback.SetInput(i, DeterministicInputFlags.Repeatable);
        }
    }
}