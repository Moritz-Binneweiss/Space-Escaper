using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace SpaceEscaper
{
    /// <summary>
    /// Paints the sky into a picture once and shows that, instead of computing the same sky again in every frame. The
    /// picture is the view from where the camera comes to rest. While the camera looks further away from there than the
    /// picture reaches, like at the start of a run, it computes the sky as if there were no picture.
    /// </summary>
    [RequireComponent(typeof(Camera), typeof(Skybox))]
    public class SkyPicture : MonoBehaviour
    {
        /// <summary>
        /// Everything the look of the picture depends on.
        /// </summary>
        private readonly struct View : IEquatable<View>
        {
            public View(Quaternion rotation, Camera camera, Light sun, Material sky)
            {
                Rotation = rotation;
                FieldOfView = camera.fieldOfView;
                Width = camera.pixelWidth;
                Height = camera.pixelHeight;
                Glow = RenderSettings.fogColor;
                ToSun = -sun.transform.forward;

                // The sliders of the sky keep working in Play Mode.
                Look = Application.isEditor ? sky.ComputeCRC() : 0;
            }

            public Quaternion Rotation { get; }

            public float FieldOfView { get; }

            public int Width { get; }

            public int Height { get; }

            public Color Glow { get; }

            public Vector3 ToSun { get; }

            public int Look { get; }

            /// <summary>
            /// How far the view reaches up from its middle, at a distance of 1.
            /// </summary>
            public float Top => Mathf.Tan(0.5f * FieldOfView * Mathf.Deg2Rad);

            // Exactly, == of Unity takes two rotations for the same that are a few pixels apart.
            public bool Equals(View other)
            {
                return Rotation.Equals(other.Rotation) && FieldOfView == other.FieldOfView && Width == other.Width
                    && Height == other.Height && Glow.Equals(other.Glow) && ToSun.Equals(other.ToSun)
                    && Look == other.Look;
            }
        }

        // The picture reaches this far beyond every edge of the view, as a share of its height. That is enough for the
        // shake of a crash, and the view of a run enters it about 4 s after the start.
        private const float k_Margin = 0.04f;

        // The sky takes about as long as a whole frame may, so it is painted in strips, one per frame.
        private const int k_StripCount = 16;

        // The quad to paint on lies between these, at a distance of 1.
        private const float k_NearPlane = 0.5f;
        private const float k_FarPlane = 2f;

        private const string k_PixelProperty = "_PicturePixel";
        private const string k_SunProperty = "_PictureSun";
        private const string k_PictureProperty = "_Picture";
        private const string k_ToPictureProperty = "_ToPicture";

        [Tooltip("Lights the planet.")]
        [SerializeField] private Light m_sun;
        [Tooltip("Shows the picture in place of the sky.")]
        [SerializeField] private Shader m_pictureShader;

        private Camera m_camera;
        private Skybox m_skybox;
        private CameraMotor m_motor;
        private Material m_sky;
        private Material m_pictureMaterial;
        private CommandBuffer m_commands;
        private MaterialPropertyBlock m_properties;
        private Mesh m_quad;
        private RenderTexture m_picture;
        private int m_paintedStrips;

        private View m_view;

        // How far the picture reaches to the right and up, at a distance of 1.
        private float m_right;
        private float m_top;

        // For tests.
        internal bool IsShown => m_skybox.material == m_pictureMaterial;

        private void Awake()
        {
            m_camera = GetComponent<Camera>();
            m_skybox = GetComponent<Skybox>();
            m_motor = GetComponent<CameraMotor>();
            m_sky = m_skybox.material;
            m_pictureMaterial = new Material(m_pictureShader);
            m_commands = new CommandBuffer { name = nameof(SkyPicture) };
            m_properties = new MaterialPropertyBlock();
            m_quad = new Mesh
            {
                vertices = new[]
                {
                    new Vector3(-1f, -1f, 1f),
                    new Vector3(-1f, 1f, 1f),
                    new Vector3(1f, 1f, 1f),
                    new Vector3(1f, -1f, 1f),
                },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
        }

        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += RenderPipelineManager_BeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= RenderPipelineManager_BeginCameraRendering;
            m_skybox.material = m_sky;
            ReleasePicture();
        }

        private void OnDestroy()
        {
            m_commands.Release();
            Destroy(m_pictureMaterial);
            Destroy(m_quad);
        }

        // Android may take the contents of a picture while the app is in the background.
        private void OnApplicationPause(bool isPaused)
        {
            if (!isPaused)
            {
                ReleasePicture();
            }
        }

        // After every LateUpdate, so the camera has moved, and before it is drawn.
        private void RenderPipelineManager_BeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (camera != m_camera)
            {
                return;
            }

            Quaternion rotation = m_motor != null ? m_motor.RestingRotation : transform.rotation;
            View view = new View(rotation, m_camera, m_sun, m_sky);
            if (m_picture == null || !m_picture.IsCreated() || !m_view.Equals(view))
            {
                m_view = view;
                PreparePicture();
            }

            if (m_paintedStrips < k_StripCount)
            {
                PaintStrip(context);
            }

            m_skybox.material = m_paintedStrips == k_StripCount && ContainsView() ? m_pictureMaterial : m_sky;
        }

        // Each pixel of the picture is one of the screen, so in the end the view shows it unchanged.
        private void PreparePicture()
        {
            int margin = Mathf.CeilToInt(k_Margin * m_view.Height);
            int width = m_view.Width + 2 * margin;
            int height = m_view.Height + 2 * margin;
            if (m_picture == null || m_picture.width != width || m_picture.height != height)
            {
                ReleasePicture();
                m_picture = new RenderTexture(width, height, GraphicsFormat.R8G8B8A8_SRGB, GraphicsFormat.None)
                {
                    name = nameof(SkyPicture),
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                };
            }

            m_picture.Create();
            m_paintedStrips = 0;

            float pixel = 2f * m_view.Top / m_view.Height;
            m_right = 0.5f * width * pixel;
            m_top = 0.5f * height * pixel;
            m_properties.SetFloat(k_PixelProperty, pixel);
            m_properties.SetVector(k_SunProperty, m_view.ToSun);

            // From a direction in the world to the one seen from the picture, and from there to its place on it, from 0
            // to 1 once the shader has divided by z.
            Matrix4x4 toPlace = Matrix4x4.identity;
            toPlace.m00 = 0.5f / m_right;
            toPlace.m11 = 0.5f / m_top;
            toPlace.m02 = 0.5f;
            toPlace.m12 = 0.5f;
            m_pictureMaterial.SetMatrix(k_ToPictureProperty,
                toPlace * Matrix4x4.Rotate(Quaternion.Inverse(m_view.Rotation)));
            m_pictureMaterial.SetTexture(k_PictureProperty, m_picture);
        }

        private void PaintStrip(ScriptableRenderContext context)
        {
            int bottom = m_picture.height * m_paintedStrips / k_StripCount;
            m_paintedStrips++;
            int top = m_picture.height * m_paintedStrips / k_StripCount;

            // Unity's cameras look along -z.
            Matrix4x4 toCamera = Matrix4x4.Scale(new Vector3(1f, 1f, -1f))
                * Matrix4x4.Rotate(Quaternion.Inverse(m_view.Rotation));
            Matrix4x4 projection = Matrix4x4.Frustum(-m_right * k_NearPlane, m_right * k_NearPlane,
                -m_top * k_NearPlane, m_top * k_NearPlane, k_NearPlane, k_FarPlane);
            Matrix4x4 quad = Matrix4x4.TRS(Vector3.zero, m_view.Rotation, new Vector3(m_right, m_top, 1f));

            m_commands.Clear();
            m_commands.SetRenderTarget(m_picture);
            m_commands.SetViewProjectionMatrices(toCamera, projection);
            m_commands.EnableScissorRect(new Rect(0f, bottom, m_picture.width, top - bottom));
            m_commands.DrawMesh(m_quad, quad, m_sky, 0, 0, m_properties);
            m_commands.DisableScissorRect();
            context.ExecuteCommandBuffer(m_commands);
        }

        // Whether all four corners of the view lie on the picture.
        private bool ContainsView()
        {
            Quaternion toPicture = Quaternion.Inverse(m_view.Rotation) * transform.rotation;
            float top = m_view.Top;
            float right = top * m_view.Width / m_view.Height;
            return Contains(toPicture * new Vector3(right, top, 1f))
                && Contains(toPicture * new Vector3(right, -top, 1f))
                && Contains(toPicture * new Vector3(-right, top, 1f))
                && Contains(toPicture * new Vector3(-right, -top, 1f));
        }

        private bool Contains(Vector3 direction)
        {
            return Mathf.Abs(direction.x) <= m_right * direction.z && Mathf.Abs(direction.y) <= m_top * direction.z;
        }

        private void ReleasePicture()
        {
            if (m_picture == null)
            {
                return;
            }

            m_picture.Release();
            Destroy(m_picture);
            m_picture = null;
        }
    }
}
