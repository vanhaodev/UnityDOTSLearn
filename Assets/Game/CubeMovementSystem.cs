using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

[BurstCompile]
public partial struct CubeMovementSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        new CubeMovementJob
        {
            dt = SystemAPI.Time.DeltaTime,
            min = new float2(-8f, -4.5f),
            max = new float2(8f, 4.5f)
        }.ScheduleParallel(); // chạy đa luồng
    }
}