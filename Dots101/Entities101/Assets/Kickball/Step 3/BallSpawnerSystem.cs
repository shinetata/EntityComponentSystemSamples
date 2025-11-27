using Tutorials.Kickball.Execute;
using Tutorials.Kickball.Integrated;
using Tutorials.Kickball.Step1;
using Tutorials.Kickball.Step2;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace Tutorials.Kickball.Step3
{
    // This UpdateBefore is necessary to ensure the balls get rendered in
    // the correct position for the frame in which they're spawned.
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct BallSpawnerSystem : ISystem
    {
        private EntityQuery ballquery;
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<BallSpawner>();
            state.RequireForUpdate<Config>();
            ballquery = SystemAPI.QueryBuilder().WithAll<Ball>().Build();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var config = SystemAPI.GetSingleton<Config>();

            // if (!Input.GetKeyDown(KeyCode.Return))
            // {
            //     return;
            // }

            if (!KickballInputBridge.GetActionDown(KickballAction.SpawnBall))
            {
                return;
            }
            if (ballquery.CalculateEntityCount() > config.MaxBallCount)
            {
                return;
            }

            var rand = new Random(123);

            // For every player, spawn a ball, position it at the player's location, and give it a random velocity.
            foreach (var transform in
                     SystemAPI.Query<RefRO<LocalTransform>>()
                         .WithAll<Player>())
            {
                var ball = state.EntityManager.Instantiate(config.BallPrefab);
                var position = transform.ValueRO.Position;
                position.x = math.clamp(position.x, config.FieldMin.x, config.FieldMax.x);
                position.z = math.clamp(position.z, config.FieldMin.y, config.FieldMax.y);
                state.EntityManager.SetComponentData(ball, new LocalTransform
                {
                    Position = position,
                    Rotation = quaternion.identity,
                    Scale = 1
                });
                state.EntityManager.SetComponentData(ball, new Velocity
                {
                    // NextFloat2Direction() returns a random 2d unit vector.
                    Value = rand.NextFloat2Direction() * config.BallStartVelocity
                });
            }
        }
    }
}
