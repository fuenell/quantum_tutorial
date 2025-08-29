using Quantum;
using UnityEngine;

public class MyPlayerColorView : QuantumEntityViewComponent
{
    // 머티리얼을 변경할 렌더러 (머리 모델의 Renderer)
    Renderer _headRenderer;

    public override void OnInitialize()
    {
        // 뷰 오브젝트(또는 자식)에서 Renderer 컴포넌트를 찾아 둡니다.
        _headRenderer = GetComponentInChildren<Renderer>();
    }

    public override void OnUpdateView()
    {
        // MyPlayer 컴포넌트를 프레임에서 가져옵니다.
        var playerComp = PredictedFrame.Get<MyPlayer>(EntityRef);
        var fpColor = playerComp.color;

        // FPVector3 → Unity Color 변환 (각 축을 float로 변환)
        var unityColor = new Color(
            fpColor.X.AsFloat,
            fpColor.Y.AsFloat,
            fpColor.Z.AsFloat
        );

        // 머티리얼 컬러 적용
        if (_headRenderer != null && _headRenderer.material != null)
        {
            _headRenderer.material.color = unityColor;
        }
    }
}
