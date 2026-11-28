using UnityEngine;
using NAAD.World;

namespace NAAD.Environment.Lighting
{
    /// <summary>
    /// Time-of-day lighting profile for dynamic lighting changes.
    /// </summary>
    [System.Serializable]
    public sealed class TimeOfDayProfile
    {
        [Header("Period")]
        public string PeriodName;

        [Header("Ambient Lighting")]
        [Range(0f, 1f)]
        public float AmbientIntensity = 0.5f;

        [Range(0f, 1f)]
        public float AmbientSaturation = 0.8f;

        public Color AmbientColor = Color.white;

        [Header("Directional Light")]
        public float DirectionalIntensity = 1f;
        public Color DirectionalColor = Color.white;
        public Vector3 LightRotation = new Vector3(50f, -30f, 0f);

        [Header("Fog")]
        public Color FogColor = new Color(0.5f, 0.5f, 0.5f);
        public float FogDensity = 0.01f;
        public FogMode FogMode = FogMode.ExponentialSquared;

        [Header("Skybox")]
        public Color SkyTint = Color.white;
        public Color GroundColor = new Color(0.2f, 0.2f, 0.2f);

        [Header("Nightlife")]
        [Range(0f, 1f)]
        public float NightlifeGlow = 0.5f;
    }

    /// <summary>
    /// Manages day/night lighting profiles based on world clock period.
    /// Integrates with URP for mobile optimization.
    /// </summary>
    public sealed class LightingProfileManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private Light _directionalLight;
        [SerializeField] private float _transitionDuration = 2.0f;

        [Header("Profiles")]
        [SerializeField] private TimeOfDayProfile[] _profiles;

        private TimeOfDayProfile _currentProfile;
        private TimeOfDayProfile _targetProfile;
        private float _transitionTimer;
        private bool _isTransitioning;

        private void Awake()
        {
            InitializeDefaultProfiles();
        }

        private void InitializeDefaultProfiles()
        {
            if (_profiles != null && _profiles.Length > 0) return;

            _profiles = new TimeOfDayProfile[]
            {
                new TimeOfDayProfile
                {
                    PeriodName = "DAY",
                    AmbientIntensity = 1.0f,
                    AmbientSaturation = 0.9f,
                    AmbientColor = new Color(0.9f, 0.9f, 1.0f),
                    DirectionalIntensity = 1.2f,
                    DirectionalColor = new Color(1f, 0.98f, 0.9f),
                    LightRotation = new Vector3(60f, -45f, 0f),
                    FogColor = new Color(0.7f, 0.8f, 0.9f),
                    FogDensity = 0.005f,
                    SkyTint = new Color(0.4f, 0.6f, 0.9f),
                    GroundColor = new Color(0.3f, 0.25f, 0.2f),
                    NightlifeGlow = 0.3f
                },
                new TimeOfDayProfile
                {
                    PeriodName = "TRANSITION",
                    AmbientIntensity = 0.7f,
                    AmbientSaturation = 0.8f,
                    AmbientColor = new Color(0.8f, 0.7f, 0.6f),
                    DirectionalIntensity = 0.8f,
                    DirectionalColor = new Color(1f, 0.85f, 0.6f),
                    LightRotation = new Vector3(30f, -60f, 0f),
                    FogColor = new Color(0.6f, 0.5f, 0.4f),
                    FogDensity = 0.008f,
                    SkyTint = new Color(0.8f, 0.5f, 0.3f),
                    GroundColor = new Color(0.25f, 0.2f, 0.15f),
                    NightlifeGlow = 0.5f
                },
                new TimeOfDayProfile
                {
                    PeriodName = "NIGHT",
                    AmbientIntensity = 0.35f,
                    AmbientSaturation = 0.6f,
                    AmbientColor = new Color(0.3f, 0.35f, 0.5f),
                    DirectionalIntensity = 0.3f,
                    DirectionalColor = new Color(0.4f, 0.5f, 0.7f),
                    LightRotation = new Vector3(10f, -90f, 0f),
                    FogColor = new Color(0.1f, 0.12f, 0.2f),
                    FogDensity = 0.015f,
                    SkyTint = new Color(0.1f, 0.15f, 0.3f),
                    GroundColor = new Color(0.1f, 0.1f, 0.12f),
                    NightlifeGlow = 0.8f
                },
                new TimeOfDayProfile
                {
                    PeriodName = "LATE_NIGHT",
                    AmbientIntensity = 0.2f,
                    AmbientSaturation = 0.5f,
                    AmbientColor = new Color(0.2f, 0.22f, 0.35f),
                    DirectionalIntensity = 0.15f,
                    DirectionalColor = new Color(0.3f, 0.35f, 0.5f),
                    LightRotation = new Vector3(5f, -120f, 0f),
                    FogColor = new Color(0.08f, 0.1f, 0.15f),
                    FogDensity = 0.02f,
                    SkyTint = new Color(0.08f, 0.1f, 0.2f),
                    GroundColor = new Color(0.08f, 0.08f, 0.1f),
                    NightlifeGlow = 1.0f
                },
                new TimeOfDayProfile
                {
                    PeriodName = "AFTER_HOURS",
                    AmbientIntensity = 0.15f,
                    AmbientSaturation = 0.4f,
                    AmbientColor = new Color(0.15f, 0.18f, 0.25f),
                    DirectionalIntensity = 0.1f,
                    DirectionalColor = new Color(0.2f, 0.25f, 0.4f),
                    LightRotation = new Vector3(0f, -150f, 0f),
                    FogColor = new Color(0.05f, 0.08f, 0.12f),
                    FogDensity = 0.025f,
                    SkyTint = new Color(0.05f, 0.08f, 0.15f),
                    GroundColor = new Color(0.05f, 0.05f, 0.08f),
                    NightlifeGlow = 0.6f
                }
            };
        }

        private void Start()
        {
            if (_directionalLight == null)
            {
                _directionalLight = FindFirstObjectByType<Light>();
            }

            // Subscribe to world clock changes
            var worldClock = FindFirstObjectByType<WorldClockPresenter>();
            if (worldClock != null)
            {
                // Poll for period changes
                StartCoroutine(PollWorldClock(worldClock));
            }
        }

        private System.Collections.IEnumerator PollWorldClock(WorldClockPresenter worldClock)
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                if (worldClock.Current != null && worldClock.Current.Success)
                {
                    SetPeriod(worldClock.Current.Period);
                }
            }
        }

        /// <summary>
        /// Set the lighting profile for a specific period.
        /// </summary>
        public void SetPeriod(string periodName)
        {
            var profile = System.Array.Find(_profiles, p => p.PeriodName == periodName);
            if (profile == null)
            {
                Debug.LogWarning($"[LightingProfileManager] No profile found for period: {periodName}");
                return;
            }

            if (_currentProfile != null && _currentProfile.PeriodName == periodName)
                return; // Already on this profile

            _targetProfile = profile;
            _transitionTimer = 0f;
            _isTransitioning = true;
            _currentProfile = profile;

            Debug.Log($"[LightingProfileManager] Transitioning to {periodName}");
        }

        private void Update()
        {
            if (!_isTransitioning || _targetProfile == null) return;

            _transitionTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_transitionTimer / _transitionDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            // Interpolate lighting values
            ApplyProfile(_targetProfile, smoothT);

            if (t >= 1f)
            {
                _isTransitioning = false;
                _targetProfile = null;
                Debug.Log("[LightingProfileManager] Transition complete");
            }
        }

        private void ApplyProfile(TimeOfDayProfile profile, float blend)
        {
            // Ambient lighting
            RenderSettings.ambientIntensity = Mathf.Lerp(
                RenderSettings.ambientIntensity,
                profile.AmbientIntensity,
                blend
            );
            RenderSettings.ambientSaturation = Mathf.Lerp(
                RenderSettings.ambientSaturation,
                profile.AmbientSaturation,
                blend
            );
            RenderSettings.ambientLight = Color.Lerp(
                RenderSettings.ambientLight,
                profile.AmbientColor,
                blend
            );

            // Directional light
            if (_directionalLight != null)
            {
                _directionalLight.intensity = Mathf.Lerp(
                    _directionalLight.intensity,
                    profile.DirectionalIntensity,
                    blend
                );
                _directionalLight.color = Color.Lerp(
                    _directionalLight.color,
                    profile.DirectionalColor,
                    blend
                );
                _directionalLight.transform.rotation = Quaternion.Euler(profile.LightRotation);
            }

            // Fog
            RenderSettings.fog = true;
            RenderSettings.fogColor = Color.Lerp(
                RenderSettings.fogColor,
                profile.FogColor,
                blend
            );
            RenderSettings.fogDensity = Mathf.Lerp(
                RenderSettings.fogDensity,
                profile.FogDensity,
                blend
            );
            RenderSettings.fogMode = profile.FogMode;

            // Skybox (if using procedural skybox)
            if (RenderSettings.skybox != null)
            {
                RenderSettings.skybox.SetColor("_SkyTint", Color.Lerp(
                    RenderSettings.skybox.GetColor("_SkyTint"),
                    profile.SkyTint,
                    blend
                ));
                RenderSettings.skybox.SetColor("_GroundColor", Color.Lerp(
                    RenderSettings.skybox.GetColor("_GroundColor"),
                    profile.GroundColor,
                    blend
                ));
            }

            // Nightlife glow (for emissive materials)
            Shader.SetGlobalFloat("_NightlifeGlow", profile.NightlifeGlow);
        }

        /// <summary>
        /// Get the current lighting profile.
        /// </summary>
        public TimeOfDayProfile GetCurrentProfile()
        {
            return _currentProfile;
        }

        /// <summary>
        /// Check if a transition is in progress.
        /// </summary>
        public bool IsTransitioning => _isTransitioning;
    }
}
