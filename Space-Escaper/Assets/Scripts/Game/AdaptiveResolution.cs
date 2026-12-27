using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SpaceEscaper
{
    /// <summary>
    /// Draws the world with fewer pixels on a phone that is too slow for 60 frames per second, as ResolutionControl
    /// decides. The UI always keeps the full resolution.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class AdaptiveResolution : MonoBehaviour
    {
        // The first frames of a loaded scene take longer on every phone.
        private const float k_LoadingDuration = 1f;

        // The explosion is over before fewer pixels could help, and they would stay for a while after it.
        private const float k_ExplosionDuration = 1.5f;

        // Survives the reload of the scene, so the next run does not have to find out again how fast the phone is.
        private static ResolutionControl s_control;

        // For tests.
        internal static float Scale => UniversalRenderPipeline.asset.renderScale;

        // The editor starts Play Mode without a domain reload, so static fields would keep their
        // values from the last one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetStaticState()
        {
            s_control = null;
        }

        private void Awake()
        {
            // The editor stutters for reasons of its own. Tests switch it on.
            enabled = !Application.isEditor;
        }

        private void OnEnable()
        {
            GameManager.ShipCrashed += GameManager_ShipCrashed;
            s_control ??= new ResolutionControl();
            s_control.Skip(k_LoadingDuration);
        }

        // In the editor the asset would keep the last scale after Play Mode.
        private void OnDisable()
        {
            GameManager.ShipCrashed -= GameManager_ShipCrashed;
            UniversalRenderPipeline.asset.renderScale = 1f;
        }

        // Compares with the asset, as the component of the last scene may set it back after this one is enabled.
        private void Update()
        {
            s_control.AddFrame(Time.unscaledDeltaTime);
            UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
            if (pipeline.renderScale != s_control.Scale)
            {
                pipeline.renderScale = s_control.Scale;
            }
        }

        private void GameManager_ShipCrashed()
        {
            s_control.Skip(k_ExplosionDuration);
        }
    }
}
