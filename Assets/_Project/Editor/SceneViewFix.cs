using UnityEditor;

namespace Museum.Editor
{
    [InitializeOnLoad]
    public static class SceneViewFix
    {
        static SceneViewFix()
        {
            SceneView.duringSceneGui += OnSceneGui;
            EditorApplication.delayCall += ApplyToAll;
        }

        private static void OnSceneGui(SceneView view)
        {
            // URP 12.1.8 in this project throws in SceneView.UpdateImageEffects.
            // Disabling scene-view image effects keeps the Scene view usable.
            if (view.sceneViewState.showImageEffects)
            {
                view.sceneViewState.showImageEffects = false;
                view.Repaint();
            }
        }

        private static void ApplyToAll()
        {
            foreach (object obj in SceneView.sceneViews)
            {
                SceneView view = obj as SceneView;
                if (view == null) continue;
                view.sceneViewState.showImageEffects = false;
                view.Repaint();
            }
        }
    }
}
