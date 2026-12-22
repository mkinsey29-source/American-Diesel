using System;

namespace AmericanDiesel.Simulation
{
    public struct DownhillStabilityInput
    {
        public float ServiceBrakeInput;      // 0..1
        public bool TrailerTrolleyBrake;     // Classic trailer spike brake to pull trailer straight
        public float SpeedMps;
        public float GrossCombinationMassKg; // Tractor + Trailer + Cargo
        public float GradeSlopeSin;          // Negative = downhill, Positive = uphill
        public float KingpinAngleDegrees;    // Signed angle between tractor forward and trailer forward
        public float SurfaceForwardGrip;     // 0.15..1.25
        public bool IsTurningHard;
    }

    public struct DownhillStabilityOutput
    {
        public float BrakeTemperatureNormalized; // 0 = cool, 1 = overheated
        public float BrakeEffectivenessMultiplier; // 1.0 cool -> 0.42 severe fade
        public float JackknifeRiskNormalized;    // 0 = straight/safe, 1 = jackknifing
        public float TrailerStabilizingDragN;    // Rearward straightening force when trolley/spike brake pulled
        public bool IsBrakeFadeWarning;
        public bool IsJackknifeWarning;
    }

    /// <summary>
    /// Simulates heavy-load thermal brake fade on steep mountain/logging descents and
    /// tractor-trailer jackknife dynamics (plus the real-world Trailer Trolley/Spike Brake
    /// used by truckers to stretch out a swinging trailer downhill or in mud).
    /// </summary>
    public sealed class DownhillStabilitySimulation
    {
        private float _brakeTemp; // 0..1

        public float BrakeTemperature => _brakeTemp;

        public void ResetCool() => _brakeTemp = 0f;

        public DownhillStabilityOutput Step(DownhillStabilityInput input, float deltaTime)
        {
            float dt = Math.Max(0.001f, Math.Min(deltaTime, 0.1f));
            float absSpeed = Math.Abs(input.SpeedMps);
            float massFactor = Clamp(input.GrossCombinationMassKg / 36000f, 0.4f, 2.4f); // 36,000 kg (~80k lbs) baseline

            // Heavy service braking at speed (especially downhill) rapidly builds drum/pad heat
            float downhillMultiplier = input.GradeSlopeSin < -0.02f
                ? 1.0f + Math.Min(1.5f, Math.Abs(input.GradeSlopeSin) * 10f)
                : 1.0f;

            float heatAdded = Clamp01(input.ServiceBrakeInput) * (absSpeed / 22f) * massFactor * downhillMultiplier * 0.14f * dt;

            // Airflow cools brakes faster when moving and off the service brake
            float coolingRate = (0.032f + Math.Min(0.06f, absSpeed * 0.0022f)) * dt;
            _brakeTemp = Clamp01(_brakeTemp + heatAdded - coolingRate);

            // Above 60% temp, brake fade progressively cuts stopping power (rewarding Jake Brake + low-gear descents!)
            float fadeFactor = 1.0f;
            if (_brakeTemp > 0.60f)
            {
                float over = (_brakeTemp - 0.60f) / 0.40f;
                fadeFactor = Lerp(1.0f, 0.42f, over);
            }

            // Evaluate jackknife risk from articulation angle, speed, slick surface, and heavy downhill tractor braking
            float absAngle = Math.Abs(input.KingpinAngleDegrees);
            float angleRisk = Clamp01((absAngle - 24f) / 48f);
            float slickPushBoost = (input.ServiceBrakeInput > 0.45f && !input.TrailerTrolleyBrake && absSpeed > 5.5f && input.SurfaceForwardGrip < 0.68f)
                ? 0.25f
                : 0f;
            float turnBoost = (input.IsTurningHard && input.GradeSlopeSin < -0.04f && absSpeed > 7f) ? 0.15f : 0f;
            float jackknifeRisk = Clamp01(angleRisk + slickPushBoost + turnBoost);

            // Pulling the Trailer Trolley/Spike Brake applies controlled drag solely to the trailer axles,
            // pulling the fifth-wheel straight and cutting jackknife instability.
            float trolleyDragN = 0f;
            if (input.TrailerTrolleyBrake && absSpeed > 0.8f)
            {
                trolleyDragN = 18000f * massFactor * Clamp01(input.SurfaceForwardGrip);
                jackknifeRisk = Math.Max(0f, jackknifeRisk - 0.28f);
            }

            return new DownhillStabilityOutput
            {
                BrakeTemperatureNormalized = _brakeTemp,
                BrakeEffectivenessMultiplier = fadeFactor,
                JackknifeRiskNormalized = jackknifeRisk,
                TrailerStabilizingDragN = trolleyDragN,
                IsBrakeFadeWarning = _brakeTemp >= 0.70f,
                IsJackknifeWarning = jackknifeRisk >= 0.55f || absAngle >= 52f
            };
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}
