using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// El slider "Scale" del Game View amplía el render y hace que todo se vea
    /// borroso, incluido UI Toolkit. La escala real vive en GameView.m_ZoomArea
    /// (ZoomableArea.m_Scale, un Vector2) y en m_defaultScale.
    /// </summary>
    [InitializeOnLoad]
    public static class GameViewScaleFixer
    {
        static GameViewScaleFixer()
        {
            EditorApplication.delayCall += FixGameViewScale;
        }

        [MenuItem("Shifting Winds/Arreglar escala del Game View (1x)")]
        public static void FixGameViewScale()
        {
            Type gameViewType = FindGameViewType();
            if (gameViewType == null)
            {
                Debug.LogWarning("[ShiftingWinds] No se encontró UnityEditor.GameView.");
                return;
            }

            UnityEngine.Object[] windows = Resources.FindObjectsOfTypeAll(gameViewType);
            if (windows == null || windows.Length == 0)
                return;

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            FieldInfo zoomAreaField = gameViewType.GetField("m_ZoomArea", flags);
            FieldInfo defaultScaleField = gameViewType.GetField("m_defaultScale", flags);
            bool changed = false;

            foreach (UnityEngine.Object window in windows)
            {
                object zoomArea = zoomAreaField != null ? zoomAreaField.GetValue(window) : null;
                if (zoomArea != null)
                {
                    Type zoomType = zoomArea.GetType();
                    FieldInfo scaleField = zoomType.GetField("m_Scale", flags);
                    if (scaleField != null && scaleField.FieldType == typeof(Vector2))
                    {
                        Vector2 current = (Vector2)scaleField.GetValue(zoomArea);
                        if (Mathf.Abs(current.x - 1f) > 0.001f || Mathf.Abs(current.y - 1f) > 0.001f)
                        {
                            scaleField.SetValue(zoomArea, Vector2.one);
                            changed = true;
                        }
                    }

                    PropertyInfo scaleProperty = zoomType.GetProperty("scale", flags);
                    if (scaleProperty != null && scaleProperty.CanWrite && scaleProperty.PropertyType == typeof(Vector2))
                    {
                        Vector2 current = (Vector2)scaleProperty.GetValue(zoomArea);
                        if (Mathf.Abs(current.x - 1f) > 0.001f || Mathf.Abs(current.y - 1f) > 0.001f)
                        {
                            scaleProperty.SetValue(zoomArea, Vector2.one);
                            changed = true;
                        }
                    }
                }

                if (defaultScaleField != null && defaultScaleField.FieldType == typeof(float))
                {
                    float current = (float)defaultScaleField.GetValue(window);
                    if (Mathf.Abs(current - 1f) > 0.001f)
                    {
                        defaultScaleField.SetValue(window, 1f);
                        changed = true;
                    }
                }

                if (window is EditorWindow editorWindow)
                    editorWindow.Repaint();
            }

            if (changed)
                Debug.Log("[ShiftingWinds] Game View Scale fijado a 1x; el texto se renderiza a resolución nativa.");
        }

        private static Type FindGameViewType()
        {
            Type type = Type.GetType("UnityEditor.GameView,UnityEditor.CoreModule");
            if (type != null)
                return type;

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                type = assembly.GetType("UnityEditor.GameView");
                if (type != null)
                    return type;
            }

            return null;
        }
    }
}
