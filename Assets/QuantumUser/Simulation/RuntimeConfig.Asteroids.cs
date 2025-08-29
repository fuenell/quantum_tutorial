namespace Quantum
{
    // partial로 RuntimeConfig를 확장 하는 개념
    // DebugRunner 속 RuntimeConfig에 추가하기 위해서
    public partial class RuntimeConfig
    {
        public AssetRef<Asteroids.AsteroidsGameConfig> GameConfig;
    }
}