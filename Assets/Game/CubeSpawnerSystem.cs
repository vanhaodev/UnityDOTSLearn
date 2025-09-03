using Unity.Burst;
using Unity.Entities;

[BurstCompile]
[UpdateInGroup(typeof(InitializationSystemGroup))] // chỉ chạy lúc khởi tạo
public partial struct CubeSpawnerSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbSystem = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSystem.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        uint seed = (uint)UnityEngine.Random.Range(1, int.MaxValue);

        new CubeSpawnerJob
        {
            ecb = ecb,
            seed = seed
        }.ScheduleParallel();

        // Tắt system sau khi spawn xong
        state.Enabled = false;
    }
}
