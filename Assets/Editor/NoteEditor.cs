using UnityEditor;
using UnityEngine;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// Note bileşenini Inspector'da sarı bir yapışkan not gibi gösterir. Düzenlemek için alttaki "Düzenle" kutusunu aç.
    /// </summary>
    [CustomEditor(typeof(Note))]
    public class NoteEditor : Editor
    {
        /// <summary>Not metninin yazı stili.</summary>
        static GUIStyle noteStyle;
        /// <summary>Düzenleme alanları açık mı.</summary>
        static bool editOpen;

        /// <summary>Notu sarı kutu olarak, altında düzenleme alanlarını çizer.</summary>
        public override void OnInspectorGUI()
        {
            var note = (Note)target;
            if (noteStyle == null)
            {
                noteStyle = new GUIStyle(EditorStyles.wordWrappedLabel) { fontSize = 13, richText = true, padding = new RectOffset(10, 10, 8, 10) };
                noteStyle.normal.textColor = new Color(0.15f, 0.12f, 0.05f);
            }

            var oldColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(1f, 0.92f, 0.45f);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUI.backgroundColor = oldColor;
            EditorGUILayout.LabelField($"<b><size=15>{note.title}</size></b>\n\n{note.text}", noteStyle);
            EditorGUILayout.EndVertical();

            editOpen = EditorGUILayout.Foldout(editOpen, "Düzenle", true);
            if (editOpen) DrawDefaultInspector();
        }
    }
}
