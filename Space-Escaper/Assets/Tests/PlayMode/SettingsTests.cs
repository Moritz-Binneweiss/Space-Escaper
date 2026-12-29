using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// What the player chooses in the settings.
    /// </summary>
    public class SettingsTests : PlayModeTest
    {
        // The knob of a switch slides over in 0.15 s, between two places 24 units apart.
        private const float k_SwitchTime = 0.3f;
        private const float k_KnobTolerance = 0.5f;

        // Enough coins for a group of thousands: 1,234 in English, 1.234 in German.
        private const int k_GroupedCoins = 1234;

        // A new installation shows the default colorway. The test chooses one that differs from it in every color.
        private const string k_DefaultColorwayId = "Toxic";
        private const string k_ChosenColorwayId = "Nebula";
        private const string k_OtherLanguageId = "de";

        // Through the settings to the colorways and back with the buttons of the game. A card shows its colorway at
        // once on the screen it is on, on the screens that come on later and on the button of the hangar, which
        // showed the colorway of before already. It keeps the choice in the save and shows it again after a reload.
        [UnityTest]
        public IEnumerator ColorwaysRecolorTheWholeUi()
        {
            yield return LoadGame();

            MainMenuScreen mainMenu = FindScreen<MainMenuScreen>();
            SettingsScreen settings = FindScreen<SettingsScreen>();
            ColorwaysScreen colorways = FindScreen<ColorwaysScreen>();
            ShopScreen shop = FindScreen<ShopScreen>();
            Assert.That(ColorwayManager.Current.Id, Is.EqualTo(k_DefaultColorwayId), "A new install has a colorway");

            yield return Tap(mainMenu.HangarButton);
            yield return null;
            yield return Tap(shop.BackButton);
            yield return null;
            yield return Tap(mainMenu.SettingsButton);
            yield return null;
            Assert.That(settings.ColorwayText.text, Is.EqualTo(ColorwayManager.Current.Title));
            yield return Tap(settings.ColorwayButton);
            yield return null;

            ColorwayCard chosenCard = null;
            foreach (ColorwayCard card in colorways.Cards)
            {
                if (card.Colorway.Id == k_ChosenColorwayId)
                {
                    chosenCard = card;
                }
            }

            ColorwayData chosen = chosenCard.Colorway;
            yield return Tap(chosenCard.Button);
            Assert.That(ColorwayManager.Current, Is.EqualTo(chosen), "The card did not choose its colorway");
            Assert.That(SaveSystem.Data.ColorwayId, Is.EqualTo(chosen.Id));
            AssertSaveIsWritten("The colorway was not saved");
            foreach (ColorwayCard card in colorways.Cards)
            {
                Assert.That(card.Check.activeSelf, Is.EqualTo(card == chosenCard), $"The check at {card.name}");
            }

            AssertShowsColorway(colorways, chosen);

            yield return null;
            yield return Tap(colorways.BackButton);
            yield return null;
            Assert.That(settings.ColorwayText.text, Is.EqualTo(chosen.Title));
            AssertShowsColorway(settings, chosen);
            yield return Tap(settings.BackButton);
            yield return null;
            AssertShowsColorway(mainMenu, chosen);
            yield return Tap(mainMenu.HangarButton);
            yield return WaitForScreens();
            AssertShowsColorway(shop, chosen);
            Color buttonColor = shop.SelectOrBuyLook.GetComponent<SelectOrBuyButton>().Plate.color;
            Assert.That(GetColorDifference(buttonColor, chosen.Glow), Is.LessThan(k_ColorTolerance),
                "The hangar shows its button in the colorway of before");

            GameManager oldGameManager = GameManager.Instance;
            oldGameManager.ReturnToMenu();
            yield return WaitForReload(oldGameManager);
            Assert.That(ColorwayManager.Current, Is.EqualTo(chosen), "The reload forgot the colorway");
            AssertShowsColorway(FindScreen<MainMenuScreen>(), chosen);
        }

        // Moritz, 25.11.2026: one tap switches the language. The button of the chosen one stands in the glow color, the
        // choice is saved right away, and a reload keeps it. Numbers take the separators of the language.
        [UnityTest]
        public IEnumerator TheLanguageButtonsSwitchTheLanguage()
        {
            SaveSystem.Data.AddCoins(k_GroupedCoins);
            yield return LoadGame();

            Assert.That(LanguageManager.Current.Id, Is.EqualTo(k_TestLanguageId), "The test is not in its language");
            Assert.That(FindScreen<MainMenuScreen>().CoinText.text, Is.EqualTo("1,234"),
                "The main menu does not group the coins");
            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            yield return null;
            SettingsScreen settings = FindScreen<SettingsScreen>();
            AssertShowsLanguage(settings, k_TestLanguageId);

            yield return Tap(GetLanguageButton(settings, k_OtherLanguageId).Button);
            Assert.That(LanguageManager.Current.Id, Is.EqualTo(k_OtherLanguageId), "The button did not choose it");
            Assert.That(SaveSystem.Data.LanguageId, Is.EqualTo(k_OtherLanguageId));
            AssertSaveIsWritten("The language was not saved");
            AssertShowsLanguage(settings, k_OtherLanguageId);

            GameManager oldGameManager = GameManager.Instance;
            oldGameManager.ReturnToMenu();
            yield return WaitForReload(oldGameManager);
            Assert.That(LanguageManager.Current.Id, Is.EqualTo(k_OtherLanguageId), "The reload forgot the language");
            Assert.That(FindScreen<MainMenuScreen>().CoinText.text, Is.EqualTo("1.234"),
                "The main menu does not group the coins as the language does");

            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            yield return null;
            settings = FindScreen<SettingsScreen>();
            AssertShowsLanguage(settings, k_OtherLanguageId);
            yield return Tap(GetLanguageButton(settings, k_TestLanguageId).Button);
            Assert.That(LanguageManager.Current.Id, Is.EqualTo(k_TestLanguageId), "The button did not choose it back");
            AssertShowsLanguage(settings, k_TestLanguageId);
        }

        // Letting go of the slider for the sound effects plays a coin at the new volume, not every step on the way
        // there. Set back at the end, as the audio system keeps it for the other tests.
        [UnityTest]
        public IEnumerator TheSfxSliderSoundsWhenLetGo()
        {
            yield return LoadGame();
            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            yield return WaitForScreens();

            Slider slider = FindScreen<SettingsScreen>().SfxSlider;
            float volume = AudioSystem.Instance.SfxVolume;
            PointerEventData finger = AimAt(slider);
            List<RaycastResult> hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(finger, hits);
            Assert.That(hits, Is.Not.Empty, "Nothing on the slider takes a finger");
            ListenToEffects();
            finger.pointerPressRaycast = hits[0];
            GameObject pressed = ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, finger,
                ExecuteEvents.pointerDownHandler);
            Assert.That(pressed, Is.EqualTo(slider.gameObject), "The finger does not reach the slider");
            Assert.That(AudioSystem.Instance.SfxVolume, Is.Not.EqualTo(volume), "The finger does not move the slider");
            Assert.That(PlayedEffects, Is.Empty, "The slider sounds before the finger lets go");
            ExecuteEvents.Execute(pressed, finger, ExecuteEvents.pointerUpHandler);
            AudioSystem.Instance.SetSfxVolume(volume);
            Assert.That(PlayedEffects, Is.EqualTo(new[] { AudioSystem.Instance.NewSounds.CoinPickup }),
                "The new volume cannot be heard");
        }

        // A switch in the settings slides its knob over instead of letting it jump. The one of the Classic Mode would
        // reload the scene.
        [UnityTest]
        public IEnumerator SwitchesSlideTheirKnob()
        {
            yield return LoadGame();
            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            Toggle toggle = FindScreen<SettingsScreen>().VibrationToggle;
            RectTransform knob = toggle.GetComponent<ToggleSwitch>().Knob;
            yield return WaitForScreens();

            bool wasOn = toggle.isOn;
            float startPlace = knob.anchoredPosition.x;
            yield return Tap(toggle);
            Assert.That(toggle.isOn, Is.Not.EqualTo(wasOn), "The tap does not switch it");
            List<float> places = new List<float> { knob.anchoredPosition.x };
            float startTime = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - startTime < k_SwitchTime)
            {
                yield return null;
                places.Add(knob.anchoredPosition.x);
            }

            float endPlace = places[places.Count - 1];
            Assert.That(Mathf.Abs(endPlace - startPlace), Is.GreaterThan(k_KnobTolerance), "The knob does not move");
            Assert.That(places.Exists(place => Mathf.Abs(place - startPlace) > k_KnobTolerance
                && Mathf.Abs(place - endPlace) > k_KnobTolerance), Is.True, "The knob jumps instead of sliding");
        }

        // Every element with a role on a screen that is on shows it in the colorway, a glow with the image of its
        // color.
        private static void AssertShowsColorway(Component screen, ColorwayData colorway)
        {
            ColorwayTint[] tints = screen.GetComponentsInChildren<ColorwayTint>();
            Assert.That(tints, Is.Not.Empty, $"Nothing on {screen.name} follows the colorway");
            foreach (ColorwayTint tint in tints)
            {
                Graphic graphic = tint.GetComponent<Graphic>();
                Assert.That(GetColorDifference(graphic.color, tint.GetColor(colorway)), Is.LessThan(k_ColorTolerance),
                    $"{tint.name} on {screen.name} is not in {colorway.Title}");
                if (tint.IsGlow)
                {
                    Assert.That(((Image)graphic).sprite, Is.EqualTo(tint.GetGlowImage(colorway)),
                        $"{tint.name} on {screen.name} shows the glow of another colorway");
                }
            }
        }

        private static LanguageButton GetLanguageButton(SettingsScreen settings, string languageId)
        {
            foreach (LanguageButton button in settings.LanguageButtons)
            {
                if (button.Language.Id == languageId)
                {
                    return button;
                }
            }

            Assert.Fail("The settings have no button for " + languageId);
            return null;
        }

        // The button of the language in the glow color, the others white, and every text of the screen in the language.
        private static void AssertShowsLanguage(SettingsScreen settings, string languageId)
        {
            foreach (LanguageButton button in settings.LanguageButtons)
            {
                bool isChosen = button.Language.Id == languageId;
                Color expected = isChosen ? ColorwayManager.Current.Glow : Color.white;
                Assert.That(GetColorDifference(button.Plate.color, expected), Is.LessThan(k_ColorTolerance),
                    $"The button of {button.Language.Id} is not {(isChosen ? "in the glow color" : "white")}");
            }

            foreach (LocalizedText text in settings.GetComponentsInChildren<LocalizedText>())
            {
                string expected = LanguageManager.Get(text.Key);
                if (expected.IndexOf('{') < 0)
                {
                    Assert.That(text.Text.text, Is.EqualTo(expected), $"{text.name} is not in {languageId}");
                }
            }
        }
    }
}
