using Tutorials.Kickball.Execute;
using Tutorials.Kickball.Step1;
using Tutorials.Kickball.Step2;
using Tutorials.Kickball.Step3;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Tutorials.Kickball.Step4
{
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct NewBallMovementSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<NewBallMovement>();
            state.RequireForUpdate<Config>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var config = SystemAPI.GetSingleton<Config>();
            var obstacleQuery = SystemAPI.QueryBuilder().WithAll<LocalTransform, Obstacle>().Build();
            var minDist = config.ObstacleRadius + 0.5f; // the ball radius is 0.5f

            var job = new BallMovementJob
            {
                ObstacleTransforms = obstacleQuery.ToComponentDataArray<LocalTransform>(state.WorldUpdateAllocator),
                DecayFactor = config.BallVelocityDecay * SystemAPI.Time.DeltaTime,
                DeltaTime = SystemAPI.Time.DeltaTime,
                MinDistToObstacleSQ = minDist * minDist,
                FieldMin = config.FieldMin,
                FieldMax = config.FieldMax
            };
            job.ScheduleParallel();
        }
    }

    // The implicit query of this IJobEntity matches all entities having LocalTransform, Velocity, and Ball components.
    [WithAll(typeof(Ball))]
    [BurstCompile]
    public partial struct BallMovementJob : IJobEntity
    {
        [ReadOnly] public NativeArray<LocalTransform> ObstacleTransforms;
        public float DecayFactor;
        public float DeltaTime;
        public float MinDistToObstacleSQ;
        public float2 FieldMin;
        public float2 FieldMax;

        public void Execute(ref LocalTransform transform, ref Velocity velocity, in CarryEnabled carryEnabled)
        {
            // Skip the ball if it's being carried (Relevant in Step 5)
            if (carryEnabled.Value)
            {
                return;
            }
            
            if (velocity.Value.Equals(float2.zero))
            {
                return;
            }

            var magnitude = math.length(velocity.Value);
            var newPosition = transform.Position +
                         new float3(velocity.Value.x, 0, velocity.Value.y) * DeltaTime;
            foreach (var obstacleTransform in ObstacleTransforms)
            {
                if (math.distancesq(newPosition, obstacleTransform.Position) <= MinDistToObstacleSQ)
                {
                    newPosition = DeflectBall(transform.Position, obstacleTransform.Position, ref velocity, magnitude, DeltaTime);
                    break;
                }
            }

            ApplyBoundary(ref newPosition, ref velocity.Value, FieldMin, FieldMax);
            transform.Position = newPosition;

            var newMagnitude = math.max(magnitude - DecayFactor, 0);
            velocity.Value = math.normalizesafe(velocity.Value) * newMagnitude;
        }

        private float3 DeflectBall(float3 ballPos, float3 obstaclePos, ref Velocity velocity, float magnitude, float dt)
        {
            var obstacleToBallVector = math.normalize((ballPos - obstaclePos).xz);
            velocity.Value = math.reflect(math.normalize(velocity.Value), obstacleToBallVector) * magnitude;
            return ballPos + new float3(velocity.Value.x, 0, velocity.Value.y) * dt;
        }

        static void ApplyBoundary(ref float3 position, ref float2 velocity, float2 min, float2 max)
        {
            if (position.x < min.x || position.x > max.x)
            {
                position.x = math.clamp(position.x, min.x, max.x);
                velocity.x = -velocity.x;
            }

            if (position.z < min.y || position.z > max.y)
            {
                position.z = math.clamp(position.z, min.y, max.y);
                velocity.y = -velocity.y;
            }
        }
    }
}
