using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    public class ShipWreckTests
    {
        private const string k_CatalogPath = "Assets/Data/Ships/ShipCatalog.asset";
        private const string k_PlayershipPath = "Assets/Prefabs/Ships/Playership.prefab";
        private const string k_ExplosionField = "m_explosionVfx";
        private const string k_HullColorProperty = "_HullColor";
        private const string k_StripeColorProperty = "_StripeColor";
        private const float k_ColorTolerance = 0.005f;

        private ShipCatalog m_catalog;
        private GameObject m_explosion;
        private ShipWreck m_wreck;

        [SetUp]
        public void CreateExplosion()
        {
            m_catalog = AssetDatabase.LoadAssetAtPath<ShipCatalog>(k_CatalogPath);
            GameObject playership = AssetDatabase.LoadAssetAtPath<GameObject>(k_PlayershipPath);
            SerializedObject motor = new SerializedObject(playership.GetComponentInChildren<PlayerMotor>());
            m_explosion = (GameObject)Object.Instantiate(motor.FindProperty(k_ExplosionField).objectReferenceValue);
            m_wreck = m_explosion.GetComponent<ShipWreck>();
            Assert.That(m_wreck, Is.Not.Null, "The explosion of the ship has no wreck.");
        }

        [TearDown]
        public void DestroyExplosion()
        {
            Object.DestroyImmediate(m_explosion);
        }

        // A painted piece the wreck does not know would fly off in the colors of the material, whatever ship crashed.
        [Test]
        public void EveryPaintedPieceHasThePaintOfTheShip()
        {
            MaterialPropertyBlock paint = new MaterialPropertyBlock();
            foreach (ShipData ship in m_catalog.Ships)
            {
                int paintedPieces = 0;
                m_wreck.ShowShip(ship);
                foreach (ParticleSystemRenderer piece in m_explosion.GetComponentsInChildren<ParticleSystemRenderer>())
                {
                    if (!IsPainted(piece))
                    {
                        continue;
                    }

                    string message = ship.name + " on " + piece.name;
                    paintedPieces++;
                    piece.GetPropertyBlock(paint);
                    AssertSameColor(paint.GetColor(k_HullColorProperty), ship.HullColor, message);
                    AssertSameColor(paint.GetColor(k_StripeColorProperty), ship.StripeColor, message);
                }

                Assert.That(paintedPieces, Is.GreaterThan(0), "Nothing on the wreck is painted.");
            }
        }

        [Test]
        public void TheWingsAreTheOnesOfTheShip()
        {
            foreach (ShipData ship in m_catalog.Ships)
            {
                int wings = 0;
                m_wreck.ShowShip(ship);
                foreach (ParticleSystemRenderer piece in m_explosion.GetComponentsInChildren<ParticleSystemRenderer>())
                {
                    if (piece.mesh == ship.TornWing)
                    {
                        wings++;
                    }
                }

                Assert.That(wings, Is.EqualTo(1), ship.name);
            }
        }

        // The mesh knows where the paint is: green is the share of the hull paint, blue the one of the stripes. The
        // rocks share the shader of the wreck, but have neither.
        private static bool IsPainted(ParticleSystemRenderer piece)
        {
            if (!piece.sharedMaterial.HasColor(k_HullColorProperty))
            {
                return false;
            }

            Mesh[] meshes = new Mesh[piece.meshCount];
            piece.GetMeshes(meshes);
            foreach (Mesh mesh in meshes)
            {
                foreach (Color32 color in mesh.colors32)
                {
                    if (color.g > 0 || color.b > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static void AssertSameColor(Color shown, Color expected, string message)
        {
            Assert.That(shown.r, Is.EqualTo(expected.r).Within(k_ColorTolerance), message);
            Assert.That(shown.g, Is.EqualTo(expected.g).Within(k_ColorTolerance), message);
            Assert.That(shown.b, Is.EqualTo(expected.b).Within(k_ColorTolerance), message);
        }
    }
}
