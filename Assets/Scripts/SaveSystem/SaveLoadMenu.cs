using UnityEngine;

namespace GTAIndonesia.SaveSystem
{
    /// <summary>Simple three-slot save/load menu. Add to an active scene object.</summary>
    public sealed class SaveLoadMenu : MonoBehaviour
    {
        [SerializeField] private bool visible = true;
        private void OnGUI()
        {
            if (!visible) return;
            float width = 300f;
            GUILayout.BeginArea(new Rect(Screen.width - width - 16f, 16f, width, 230f), GUI.skin.box);
            GUILayout.Label("SAVE / LOAD");
            for (int slot = 0; slot < SaveSlotService.SlotCount; slot++)
            {
                int current = slot;
                string saved = SaveSlotService.GetSavedAt(current);
                GUILayout.BeginHorizontal();
                GUILayout.Label("Slot " + (current + 1) + (string.IsNullOrEmpty(saved) ? " — kosong" : " — " + saved), GUILayout.Width(205f));
                if (GUILayout.Button("Simpan", GUILayout.Width(72f)))
                    if (!SaveSlotService.Save(current)) Debug.LogWarning("Save gagal: pastikan Player ada di scene.");
                if (SaveSlotService.HasSlot(current) && GUILayout.Button("Muat", GUILayout.Width(56f)))
                    if (!SaveSlotService.Load(current)) Debug.LogWarning("Data slot tidak valid.");
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }
    }
}
