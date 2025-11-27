using Tutorials.Kickball.Execute;
using Tutorials.Kickball.Step1;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Tutorials.Kickball.Step2
{
    [UpdateAfter(typeof(ObstacleSpawnerSystem))]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct PlayerSpawnerSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PlayerSpawner>();
            state.RequireForUpdate<Config>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // We only want to spawn players in one frame. Disabling the system stops it from updating again after this one time.
            state.Enabled = false;

            var config = SystemAPI.GetSingleton<Config>();
            
            // higher-level API
            // This "foreach query" is transformed by source-gen into code resembling the #else below.
            // For every entity having a LocalTransform and Obstacle component, a read-only reference to
            // the LocalTransform is assigned to 'obstacleTransform'.
            foreach (var obstacleTransform in
                     SystemAPI.Query<RefRO<LocalTransform>>().
                         WithAll<Obstacle>())
            {
                // Create a player entity from the prefab.
                var player = state.EntityManager.Instantiate(config.PlayerPrefab);

                // Set the new player's transform (a position offset from the obstacle).
                var position = new float3
                {
                    x = obstacleTransform.ValueRO.Position.x + config.PlayerOffset,
                    y = 1,
                    z = obstacleTransform.ValueRO.Position.z + config.PlayerOffset
                };

                position.x = math.clamp(position.x, config.FieldMin.x, config.FieldMax.x);
                position.z = math.clamp(position.z, config.FieldMin.y, config.FieldMax.y);

                state.EntityManager.SetComponentData(player, new LocalTransform
                {
                    Position = position,
                    Scale = 1,  // If we didn't set Scale and Rotation, they would default to zero (which is bad!)
                    Rotation = quaternion.identity
                });
            }
        }
    }
}
