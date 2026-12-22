using System;
using UnityEngine;

namespace AmericanDiesel.Runtime.World
{
    public enum WeatherPreset
    {
        Clear = 0,
        Overcast = 1,
        Rain = 2,
        HeavyStormFog = 3
    }

    public class WeatherManager : MonoBehaviour
    {
        public static WeatherManager Instance { get; private set; }

        [Header("Scene References")]
        [SerializeField] private Light sunLight;
        [SerializeField] private ParticleSystem rainParticles;
        [SerializeField] private Transform followTarget;
        [SerializeField] private Material[] wettableAsphaltMaterials;

        [Header("Weather State")]
        [SerializeField] private WeatherPreset currentWeather = WeatherPreset.Clear;
        [SerializeField] private float transitionSpeed = 0.25f;

        private float _wetness;
        private float _targetWetness;
        private float _targetFogDensity;
        private float _targetSunIntensity;
        private Color _targetFogColor = new Color(0.68f, 0.77f, 0.86f);
        private Color _targetSunColor = new Color(1.0f, 0.96f, 0.88f);

        public WeatherPreset CurrentWeather => currentWeather;
        public float Wetness => _wetness;
        public bool IsRaining => currentWeather == WeatherPreset.Rain || currentWeather == WeatherPreset.HeavyStormFog;

        public event Action<WeatherPreset> OnWeatherChanged;

        private void Awake()
        {
            Instance = this;
            ApplyWeatherTargets(currentWeather, immediate: true);
        }

        public void BindReferences(Light directionalLight, ParticleSystem rainEmitter, Transform target, Material[] asphaltMaterials = null)
        {
            sunLight = directionalLight;
            rainParticles = rainEmitter;
            followTarget = target;
            wettableAsphaltMaterials = asphaltMaterials;
            ApplyWeatherTargets(currentWeather, immediate: true);
        }

        public void SetWeather(WeatherPreset preset, bool immediate = false)
        {
            currentWeather = preset;
            ApplyWeatherTargets(preset, immediate);
            OnWeatherChanged?.Invoke(currentWeather);
        }

        public void CycleWeather()
        {
            int next = ((int)currentWeather + 1) % 4;
            SetWeather((WeatherPreset)next, immediate: false);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _wetness = Mathf.MoveTowards(_wetness, _targetWetness, dt * transitionSpeed);

            if (sunLight != null)
            {
                sunLight.intensity = Mathf.Lerp(sunLight.intensity, _targetSunIntensity, dt * 1.5f);
                sunLight.color = Color.Lerp(sunLight.color, _targetSunColor, dt * 1.5f);
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, _targetFogDensity, dt * 1.2f);
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, _targetFogColor, dt * 1.2f);

            if (rainParticles != null && followTarget != null)
            {
                rainParticles.transform.position = followTarget.position + new Vector3(0f, 18f, 0f);
            }

            UpdateAsphaltWetness();
        }

        private void ApplyWeatherTargets(WeatherPreset preset, bool immediate)
        {
            float rainRate = 0f;

            switch (preset)
            {
                case WeatherPreset.Clear:
                    _targetWetness = 0.0f;
                    _targetSunIntensity = 1.35f;
                    _targetSunColor = new Color(1.0f, 0.96f, 0.88f);
                    _targetFogDensity = 0.0012f;
                    _targetFogColor = new Color(0.66f, 0.78f, 0.90f);
                    break;

                case WeatherPreset.Overcast:
                    _targetWetness = 0.22f;
                    _targetSunIntensity = 0.78f;
                    _targetSunColor = new Color(0.80f, 0.84f, 0.90f);
                    _targetFogDensity = 0.0045f;
                    _targetFogColor = new Color(0.56f, 0.61f, 0.66f);
                    break;

                case WeatherPreset.Rain:
                    _targetWetness = 0.72f;
                    _targetSunIntensity = 0.52f;
                    _targetSunColor = new Color(0.68f, 0.74f, 0.82f);
                    _targetFogDensity = 0.0085f;
                    _targetFogColor = new Color(0.42f, 0.48f, 0.54f);
                    rainRate = 450f;
                    break;

                case WeatherPreset.HeavyStormFog:
                    _targetWetness = 1.0f;
                    _targetSunIntensity = 0.34f;
                    _targetSunColor = new Color(0.54f, 0.60f, 0.68f);
                    _targetFogDensity = 0.0175f;
                    _targetFogColor = new Color(0.32f, 0.37f, 0.42f);
                    rainRate = 950f;
                    break;
            }

            if (immediate)
            {
                _wetness = _targetWetness;
                if (sunLight != null)
                {
                    sunLight.intensity = _targetSunIntensity;
                    sunLight.color = _targetSunColor;
                }
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogDensity = _targetFogDensity;
                RenderSettings.fogColor = _targetFogColor;
            }

            if (rainParticles != null)
            {
                var emission = rainParticles.emission;
                emission.rateOverTime = rainRate;
                if (rainRate > 0f && !rainParticles.isPlaying) rainParticles.Play();
                else if (rainRate <= 0f && rainParticles.isPlaying) rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        private void UpdateAsphaltWetness()
        {
            if (wettableAsphaltMaterials == null) return;
            float smoothness = Mathf.Lerp(0.18f, 0.86f, _wetness);
            for (int i = 0; i < wettableAsphaltMaterials.Length; i++)
            {
                Material mat = wettableAsphaltMaterials[i];
                if (mat != null && mat.HasProperty("_Smoothness"))
                {
                    mat.SetFloat("_Smoothness", smoothness);
                }
            }
        }
    }
}
