using System;

namespace AmericanDiesel.Simulation
{
    public enum DamageZone
    {
        FrontBumperGrille = 0,
        EngineDrivetrain = 1,
        ChassisUnderbody = 2,
        TiresAndAxles = 3,
        TrailerStructure = 4,
        CargoIntegrity = 5
    }

    public readonly struct DamageEventReport
    {
        public DamageZone Zone { get; }
        public float DeltaDamage { get; }
        public float NewZoneDamage { get; }
        public string CalloutMessage { get; }
        public bool IsSevereImpact { get; }

        public DamageEventReport(DamageZone zone, float delta, float newZoneDamage, string callout, bool severe)
        {
            Zone = zone;
            DeltaDamage = delta;
            NewZoneDamage = newZoneDamage;
            CalloutMessage = callout;
            IsSevereImpact = severe;
        }
    }

    /// <summary>
    /// Component-level commercial truck & trailer damage simulation.
    /// Gives immediate feedback on curb scrapes, lowboy/RGN deck scrubs, dock bumps,
    /// traffic collisions, engine horsepower derating, and repair shop pricing.
    /// </summary>
    public sealed class TruckDamageSimulation
    {
        private readonly float[] _zoneDamage = new float[6]; // 0 = pristine, 1 = destroyed

        public float GetZoneDamage(DamageZone zone) => _zoneDamage[(int)zone];

        public float OverallTractorDamage
        {
            get
            {
                return (_zoneDamage[0] * 0.20f) +
                       (_zoneDamage[1] * 0.35f) +
                       (_zoneDamage[2] * 0.25f) +
                       (_zoneDamage[3] * 0.20f);
            }
        }

        public float TrailerDamage => _zoneDamage[(int)DamageZone.TrailerStructure];
        public float CargoDamage => _zoneDamage[(int)DamageZone.CargoIntegrity];

        /// <summary>
        /// Damaged engines progressively lose pulling horsepower (down to 55% at severe damage).
        /// </summary>
        public float EnginePowerMultiplier
        {
            get
            {
                float eng = _zoneDamage[(int)DamageZone.EngineDrivetrain];
                if (eng < 0.20f) return 1.0f;
                return Lerp(1.0f, 0.55f, (eng - 0.20f) / 0.80f);
            }
        }

        public DamageEventReport RecordImpact(
            DamageZone primaryZone,
            float impactSpeedMps,
            string hitObjectLabel,
            bool isTrailerHit = false)
        {
            // Ignore gentle micro-touches (like kissing a rubber dock bumper slowly under 1.2 m/s!)
            if (impactSpeedMps < 1.35f)
            {
                return new DamageEventReport(primaryZone, 0f, _zoneDamage[(int)primaryZone], string.Empty, false);
            }

            float intensity = Clamp01((impactSpeedMps - 1.35f) / 14.0f);
            float delta = 0.015f + intensity * 0.28f;
            bool severe = impactSpeedMps >= 6.5f;

            ApplyZoneDelta(primaryZone, delta);

            // Hard front impacts bleed into the engine/radiator; trailer hits bleed into cargo integrity
            if (primaryZone == DamageZone.FrontBumperGrille && impactSpeedMps >= 4.2f)
            {
                ApplyZoneDelta(DamageZone.EngineDrivetrain, delta * 0.55f);
            }
            if (isTrailerHit || primaryZone == DamageZone.TrailerStructure)
            {
                ApplyZoneDelta(DamageZone.CargoIntegrity, delta * 0.65f);
            }

            string verb = impactSpeedMps < 3.5f ? "SCRAPED" : (severe ? "HEAVY IMPACT" : "HIT");
            string label = string.IsNullOrWhiteSpace(hitObjectLabel) ? primaryZone.ToString() : hitObjectLabel;
            string msg = $"{verb}: {label} (-{delta * 100f:0.0}% {FormatZoneName(primaryZone)})";

            return new DamageEventReport(primaryZone, delta, _zoneDamage[(int)primaryZone], msg, severe);
        }

        public DamageEventReport RecordUnderbodyCurbScrub(float speedMps, bool isLowboyRgn)
        {
            if (speedMps < 0.8f) return new DamageEventReport(DamageZone.ChassisUnderbody, 0f, _zoneDamage[(int)DamageZone.ChassisUnderbody], string.Empty, false);

            float delta = Clamp(0.008f + speedMps * 0.004f, 0.008f, 0.06f);
            ApplyZoneDelta(DamageZone.ChassisUnderbody, delta);
            if (isLowboyRgn)
            {
                ApplyZoneDelta(DamageZone.TrailerStructure, delta * 0.6f);
            }

            string msg = isLowboyRgn
                ? $"RGN LOWBOY DECK SCRAPED CURB! (-{delta * 100f:0.0}%)"
                : $"UNDERBODY / BUMPER SCRAPED! (-{delta * 100f:0.0}%)";

            return new DamageEventReport(DamageZone.ChassisUnderbody, delta, _zoneDamage[(int)DamageZone.ChassisUnderbody], msg, false);
        }

        public DamageEventReport RecordExcessiveCornerRoll(float lateralG, float safeLimitG)
        {
            if (lateralG <= safeLimitG)
            {
                return new DamageEventReport(DamageZone.CargoIntegrity, 0f, CargoDamage, string.Empty, false);
            }

            float excess = Clamp01((lateralG - safeLimitG) / 0.25f);
            float delta = 0.015f + excess * 0.08f;
            ApplyZoneDelta(DamageZone.CargoIntegrity, delta);
            ApplyZoneDelta(DamageZone.TiresAndAxles, delta * 0.4f);

            return new DamageEventReport(
                DamageZone.CargoIntegrity,
                delta,
                CargoDamage,
                $"TOO FAST IN CORNER! CARGO SHIFTED (-{delta * 100f:0.0}%)",
                excess > 0.5f);
        }

        public bool HasAnyRepairableDamage => EstimateRepairCostUsd() > 0;

        public int EstimateRepairCostUsd()
        {
            float sum = _zoneDamage[0] * 4200f
                      + _zoneDamage[1] * 9500f
                      + _zoneDamage[2] * 5800f
                      + _zoneDamage[3] * 3600f
                      + _zoneDamage[4] * 4500f;
            return (int)Math.Round(sum);
        }

        public void RepairAll()
        {
            for (int i = 0; i < _zoneDamage.Length; i++) _zoneDamage[i] = 0f;
        }

        public void ResetCargoDamage()
        {
            _zoneDamage[(int)DamageZone.CargoIntegrity] = 0f;
        }

        private void ApplyZoneDelta(DamageZone zone, float delta)
        {
            int idx = (int)zone;
            _zoneDamage[idx] = Clamp01(_zoneDamage[idx] + Math.Max(0f, delta));
        }

        private static string FormatZoneName(DamageZone zone)
        {
            switch (zone)
            {
                case DamageZone.FrontBumperGrille: return "Bumper/Grille";
                case DamageZone.EngineDrivetrain: return "Engine";
                case DamageZone.ChassisUnderbody: return "Frame/Deck";
                case DamageZone.TiresAndAxles: return "Tires/Axles";
                case DamageZone.TrailerStructure: return "Trailer";
                case DamageZone.CargoIntegrity: return "Cargo";
                default: return "Rig";
            }
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}
