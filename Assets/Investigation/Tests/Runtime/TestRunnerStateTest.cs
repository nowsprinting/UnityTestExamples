// Copyright (c) 2026 Koji Hasegawa.
// This software is released under the MIT License.

using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Investigation
{
    [TestFixture]
    public class TestRunnerStateTest
    {
        [Test]
        [Order(0)]
        [Timeout(1000)]
        public void PlayModeテスト実行中_DontDestroyOnLoadは空()
        {
            var scene = GetDontDestroyOnLoadScene();

            Assert.That(scene.GetRootGameObjects(), Is.Empty);
        }

        [Test]
        [Order(1)]
        [Timeout(1000)]
        public async Task LoadSceneSingle_テストランナーはシーンに属さず残る()
        {
            // Not a search by scene or name: the runner leaves the active scene once a test loads a scene,
            // and runner objects left over from earlier runs share its name.
            var controller = (MonoBehaviour)System.Type
                .GetType("UnityEngine.TestTools.TestRunner.PlaymodeTestsController, UnityEngine.TestRunner", true)
                .GetProperty("ActiveController")
                .GetValue(null);
            var runner = controller.gameObject;

            SceneManager.LoadScene("ContainScenesInBuild", LoadSceneMode.Single);
            await UniTask.NextFrame();

            Assert.That(runner.GetComponents<Component>().Select(x => x.GetType().FullName),
                Does.Contain("UnityEngine.TestTools.TestRunner.PlaymodeTestsController"), "components");
            Assert.That(runner.scene.IsValid(), Is.False, "belongs to a scene");
            Assert.That(runner.activeInHierarchy, Is.True, "active");
            Assert.That(runner.hideFlags, Is.EqualTo(HideFlags.DontSave), "hideFlags");
        }

        [Test]
        [Order(2)]
        [Timeout(1000)]
        public async Task LoadSceneSingle後のテスト_2フレーム進んで終了する()
        {
            var before = Time.frameCount;

            await UniTask.NextFrame();
            await UniTask.NextFrame();

            Assert.That(Time.frameCount, Is.EqualTo(before + 2));
        }

        private static Scene GetDontDestroyOnLoadScene()
        {
            var probe = new GameObject();
            Object.DontDestroyOnLoad(probe);
            var scene = probe.scene;
            // Not Destroy: the probe must be gone before the root objects are enumerated.
            Object.DestroyImmediate(probe);
            return scene;
        }
    }
}
