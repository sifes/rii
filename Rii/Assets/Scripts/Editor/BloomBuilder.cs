using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rii.EditorTools
{
    /// <summary>Вмикає Bloom на рівні. У меню постобробки немає.</summary>
    internal static class BloomBuilder
    {
        // М'який поріг URP починається з половини заданого. 1,4 у лінійному просторі — це 2,1,
        // тож білий текст із яскравістю 1 ореолу не дає, а світні спрайти дають.
        private const float Threshold = 1.4f;

        public static void AddToScene(string profilePath)
        {
            Camera.main.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            var volume = new GameObject("Volume").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = LoadOrCreate(profilePath);
        }

        private static VolumeProfile LoadOrCreate(string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (existing != null)
                return existing;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            var bloom = profile.Add<Bloom>();
            bloom.name = nameof(Bloom);
            bloom.threshold.Override(Threshold);
            bloom.intensity.Override(9f);
            bloom.scatter.Override(0.45f);
            AssetDatabase.AddObjectToAsset(bloom, profile);
            AssetDatabase.SaveAssets();
            return profile;
        }
    }
}
