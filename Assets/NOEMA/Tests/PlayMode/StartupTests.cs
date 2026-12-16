using NUnit.Framework;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using NOEMA.Presentation;

namespace NOEMA.Tests
{
    internal class StartupTests
    {
        [UnityTest]
        public IEnumerator SceneRestartsWithSameSequence()
        {
            string previous = null;
            for (int i=0;i<2;i++)
            {
                yield return SceneManager.LoadSceneAsync("Assets/NOEMA/Scenes/Bootstrap.unity");
                yield return null;
                var roots = UnityEngine.Object.FindObjectsByType<Bootstrap>(UnityEngine.FindObjectsSortMode.None);
                Assert.AreEqual(1,roots.Length);
                Assert.IsNotEmpty(roots[0].Sample);
                Assert.IsNotNull(UnityEngine.Camera.main);
                if (i>0) Assert.AreEqual(previous,roots[0].Sample);
                previous = roots[0].Sample;
            }
        }
    }
}
