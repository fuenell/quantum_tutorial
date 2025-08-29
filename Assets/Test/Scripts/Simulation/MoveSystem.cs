using UnityEngine.Scripting;

namespace Quantum
{
    [Preserve]
    public class MoveSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            //UnityEngine.Debug.Log($"[Frame] Tick = {f.Number}");
        }

    }
}
