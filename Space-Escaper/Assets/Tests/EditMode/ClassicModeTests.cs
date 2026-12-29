using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The Classic Mode shows the game of today with the models of 2020, so everything it swaps needs one of then.
    /// </summary>
    public class ClassicModeTests
    {
        private const string k_LookPath = "Assets/Data/ClassicMode/Resources/ClassicLook.asset";
        private const string k_ShipCatalogPath = "Assets/Data/Ships/ShipCatalog.asset";
        private const string k_CoinPath = "Assets/Prefabs/Coin/Coin.prefab";

        // Around the coins of today, not around those of 2020.
        private const string k_CoinGlowName = "Glow";

        // Pictures imported smaller are a few hundredths of a percent off, as their sides are whole pixels.
        private const float k_ShapeTolerance = 0.01f;

        private static readonly string[] s_TrackFolders = { "Assets/Prefabs/Chunks", "Assets/Prefabs/AsteroidFields" };

        // Whatever has no model of 2020 would stand among the old ones as it is today.
        [Test]
        public void EverythingOnTheTrackHasItsModelOf2020()
        {
            ClassicLook look = AssetDatabase.LoadAssetAtPath<ClassicLook>(k_LookPath);
            HashSet<string> problems = new HashSet<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", s_TrackFolders))
            {
                GameObject tile = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (MeshFilter filter in tile.GetComponentsInChildren<MeshFilter>(true))
                {
                    ClassicTrackPiece piece = look.FindTrackPiece(filter.sharedMesh);
                    bool isComplete = piece != null && piece.ClassicMesh != null && piece.ClassicMaterial != null;
                    if (!isComplete && filter.name != k_CoinGlowName)
                    {
                        problems.Add(filter.sharedMesh.name + " in " + tile.name);
                    }
                }
            }

            Assert.That(problems, Is.Empty);
        }

        // The glow of the coins has no model of 2020 on purpose. It has to stay in the list all the same, or it would
        // shine around the old coins.
        [Test]
        public void TheGlowOfTheCoinsGoesOut()
        {
            ClassicLook look = AssetDatabase.LoadAssetAtPath<ClassicLook>(k_LookPath);
            GameObject coin = AssetDatabase.LoadAssetAtPath<GameObject>(k_CoinPath);
            MeshFilter glow = System.Array.Find(coin.GetComponentsInChildren<MeshFilter>(true),
                filter => filter.name == k_CoinGlowName);
            Assert.That(glow, Is.Not.Null, "The coin has no glow");
            ClassicTrackPiece piece = look.FindTrackPiece(glow.sharedMesh);
            Assert.That(piece, Is.Not.Null, "The glow is not in the list");
            Assert.That(piece.ClassicMesh, Is.Null);
        }

        // Whoever flies a ship that came later starts the mode in the starter ship.
        [Test]
        public void TheStarterShipIsOneOf2020()
        {
            ClassicLook look = AssetDatabase.LoadAssetAtPath<ClassicLook>(k_LookPath);
            ShipCatalog catalog = AssetDatabase.LoadAssetAtPath<ShipCatalog>(k_ShipCatalogPath);
            Assert.That(look.FindShip(catalog.StarterShip), Is.Not.Null);
        }

        [Test]
        public void EveryShipOf2020HasItsModelAndItsFlame()
        {
            ClassicLook look = AssetDatabase.LoadAssetAtPath<ClassicLook>(k_LookPath);
            ShipCatalog catalog = AssetDatabase.LoadAssetAtPath<ShipCatalog>(k_ShipCatalogPath);
            List<string> problems = new List<string>();
            foreach (ShipData ship in catalog.Ships)
            {
                ClassicShip classicShip = look.FindShip(ship);
                if (classicShip != null && (classicShip.Model == null || classicShip.EngineFlame == null
                    || classicShip.HangarScale == Vector3.zero))
                {
                    problems.Add(ship.name);
                }
            }

            Assert.That(problems, Is.Empty);
        }

        // The screens show pictures of 2020, and some change them for others in the same place, like the button in the
        // hangar for a price, Select and Selected. One of another shape would be stretched there.
        [Test]
        public void NoPictureOfTheScreensIsStretched()
        {
            ClassicLook look = AssetDatabase.LoadAssetAtPath<ClassicLook>(k_LookPath);
            List<string> problems = new List<string>();
            foreach (MonoBehaviour component in look.Screens.GetComponentsInChildren<MonoBehaviour>(true))
            {
                List<Image> places = GetReferences<Image>(component);
                if (component is Image image)
                {
                    places.Add(image);
                }

                foreach (Sprite picture in GetReferences<Sprite>(component))
                {
                    if (!places.Exists(place => HasSameShape(place.rectTransform.rect.size, picture.rect.size)))
                    {
                        problems.Add(picture.name + " on " + component.name);
                    }
                }
            }

            Assert.That(problems, Is.Empty);
        }

        private static bool HasSameShape(Vector2 place, Vector2 picture)
        {
            float stretch = place.x / place.y / (picture.x / picture.y);
            return Mathf.Abs(stretch - 1f) < k_ShapeTolerance;
        }

        // What the fields of a component refer to, as the inspector shows them.
        private static List<T> GetReferences<T>(Object component) where T : Object
        {
            List<T> references = new List<T>();
            SerializedProperty property = new SerializedObject(component).GetIterator();
            while (property.NextVisible(true))
            {
                if (property.propertyType == SerializedPropertyType.ObjectReference
                    && property.objectReferenceValue is T reference)
                {
                    references.Add(reference);
                }
            }

            return references;
        }
    }
}
