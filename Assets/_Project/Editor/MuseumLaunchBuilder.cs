using UnityEditor;
using UnityEngine;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        public static Transform LaunchRocketOutside;
        public static ParticleSystem LaunchFlameOutside;

        private static void RemoveRocketAnimations(GameObject root)
        {
            // The package prefab carries an AutoPlay behaviour that requires the
            // legacy Animation. Destroy the behaviours first, then the animation.
            RocketCutawayAutoPlay[] autoplay = root.GetComponentsInChildren<RocketCutawayAutoPlay>(true);
            for (int i = 0; i < autoplay.Length; i++)
                Object.DestroyImmediate(autoplay[i]);

            RocketCutawayDirector[] directors = root.GetComponentsInChildren<RocketCutawayDirector>(true);
            for (int i = 0; i < directors.Length; i++)
                Object.DestroyImmediate(directors[i]);

            Animation[] animations = root.GetComponentsInChildren<Animation>(true);
            for (int i = 0; i < animations.Length; i++)
                Object.DestroyImmediate(animations[i]);

            Animator[] animators = root.GetComponentsInChildren<Animator>(true);
            for (int i = 0; i < animators.Length; i++)
                Object.DestroyImmediate(animators[i]);
        }

        private static void BuildOutsideLaunchRocket(Transform hall)
        {
            Transform old = hall.Find("LaunchRocketOutside");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssemblyRocketPath);
            if (prefab == null)
            {
                Debug.LogError("[MuseumBuilder] Rocket prefab not found: " + AssemblyRocketPath);
                return;
            }

            GameObject rocket = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            rocket.name = "LaunchRocketOutside";
            rocket.transform.SetParent(hall, false);
            rocket.transform.localPosition = new Vector3(-1.8f, -2.5f, 10.5f);
            rocket.transform.localRotation = Quaternion.identity;
            rocket.transform.localScale = Vector3.one * AssemblyRocketScale;
            PrefabUtility.UnpackPrefabInstance(rocket, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            RemoveRocketAnimations(rocket);

            Transform tank = MuseumUtil.FindDeep(rocket.transform, "Part_Tank");
            Transform engine = MuseumUtil.FindDeep(rocket.transform, "Part_Engine");
            Transform capsule = MuseumUtil.FindDeep(rocket.transform, "Part_Capsule");
            if (tank != null) tank.gameObject.SetActive(false);
            if (engine != null) engine.gameObject.SetActive(false);
            if (capsule != null) capsule.gameObject.SetActive(false);

            // The launch model is a full rocket, outside the glass. It rises from
            // below the window sill and is cut off by the wall above the window.
            ParticleSystem flame = CreateFlame(rocket.transform, "LaunchFlameOutside",
                new Vector3(0f, 0.02f, 0f), Quaternion.Euler(90f, 0f, 0f), 0.50f, 5.5f, 0.65f, 190);
            AddPoint(rocket.transform, "LaunchGlowOutside", new Vector3(0f, 0.35f, 0f),
                new Color(1f, 0.55f, 0.22f), 4.2f, 10f);
            AddPoint(rocket.transform, "LaunchFillOutside", new Vector3(1.4f, 2.0f, 0.9f),
                new Color(0.66f, 0.78f, 1f), 2.0f, 7f);
            AddPoint(rocket.transform, "LaunchBodyFill", new Vector3(0f, 2.5f, 0.5f),
                new Color(1f, 0.84f, 0.64f), 2.2f, 8f);

            rocket.SetActive(false);
            LaunchRocketOutside = rocket.transform;
            LaunchFlameOutside = flame;

            // Remove the old miniature rocket above the console. It was the one
            // visible flying through the room.
            GameObject oldMini = GameObject.Find("MUSEUM/Hall/FinalConsole/Rocket");
            if (oldMini != null) Object.DestroyImmediate(oldMini);

            // Make the launch console readable from both sides of the plinth.
            GameObject console = GameObject.Find("MUSEUM/Hall/FinalConsole");
            if (console != null)
            {
                Transform button = console.transform.Find("Button_Launch");
                if (button != null)
                {
                    Transform label = button.Find("Label");
                    if (label != null)
                    {
                        label.localPosition = new Vector3(0f, 0.17f, 0f);
                        Billboard billboard = label.GetComponent<Billboard>();
                        if (billboard == null) billboard = label.gameObject.AddComponent<Billboard>();
                        billboard.target = Camera.main != null ? Camera.main.transform : null;
                    }
                }

                Transform canvas = console.transform.Find("ConsoleCanvas");
                if (canvas != null)
                {
                    Billboard billboard = canvas.GetComponent<Billboard>();
                    if (billboard == null) billboard = canvas.gameObject.AddComponent<Billboard>();
                    billboard.target = Camera.main != null ? Camera.main.transform : null;
                }
            }
        }
    }
}
