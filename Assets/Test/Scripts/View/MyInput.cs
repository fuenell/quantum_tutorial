using Photon.Deterministic;
using Quantum;
using UnityEngine;

public class MyInput : MonoBehaviour
{
    public int startFrame = 1000;

    private void Awake()
    {
        QuantumCallback.Subscribe(this, (CallbackPollInput callback) => PollInput(callback));
    }

    private void PollInput(CallbackPollInput callback)
    {
        //UnityEngine.Debug.Log($"[Frame] Tick MonoBehaviour = {callback.Frame}");
        var i = new Quantum.Input();
        // 틱이 1000 초과일 때 Right 버튼 활성화
        if (callback.Frame > startFrame)
        {
            if ((callback.Frame / 100) % 2 == 0)
            {
                i.Right = true;
            }
            else
            {
                i.Left = true;
            }

            // 결정론적으로 반복 가능하도록 설정
            callback.SetInput(i, DeterministicInputFlags.Repeatable);
        }
    }
}
