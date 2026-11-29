using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RockBalancing.Tests
{
    public sealed class ModeNavigationTests
    {
        [UnityTest]
        public IEnumerator BothModesReturnToMenuAndCanBeEnteredAgain()
        {
            yield return SceneManager.LoadSceneAsync(ModeSelection.MenuScene);
            yield return null;
            foreach (var mode in new[] { "hilltop", "arcade", "hilltop", "arcade" })
            {
                Click(mode);
                yield return WaitForScene(mode == "hilltop" ? ModeSelection.HilltopScene : ModeSelection.ArcadeScene);
                var session = Object.FindFirstObjectByType<GameSession>();
                Assert.That(session, Is.Not.Null);
                Assert.That(Object.FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(session.Pending, Is.Not.Null);
                Click("Return to mode selection");
                yield return WaitForScene(ModeSelection.MenuScene);
                Assert.That(session == null, Is.True, "Leaving a mode must dispose its session.");
                Assert.That(Object.FindFirstObjectByType<GameSession>(), Is.Null);
                Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            }
        }

        static void Click(string name)
        {
            var button = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b => b.name == name);
            Assert.That(button.interactable, Is.True);
            button.onClick.Invoke();
            // Repeated taps during loading must not launch another transition.
            button.onClick.Invoke();
        }

        static IEnumerator WaitForScene(string path)
        {
            var deadline = Time.realtimeSinceStartup + 30;
            while (SceneManager.GetActiveScene().path != path && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(path));
            yield return null;
            yield return null;
        }
    }
}
