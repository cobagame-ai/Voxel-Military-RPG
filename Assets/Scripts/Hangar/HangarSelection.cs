using UnityEngine;

namespace VoxelMilitaryRPG.Hangar
{
    public sealed class HangarSelection : MonoBehaviour
    {
        [SerializeField] private GameObject[] characterPreviews;
        [SerializeField] private int selectedIndex;

        public int SelectedIndex => selectedIndex;

        public void Select(int index)
        {
            if (characterPreviews == null || characterPreviews.Length == 0) return;
            selectedIndex = Mathf.Clamp(index, 0, characterPreviews.Length - 1);
            for (var i = 0; i < characterPreviews.Length; i++)
                if (characterPreviews[i] != null) characterPreviews[i].SetActive(i == selectedIndex);
        }

        private void Start() => Select(selectedIndex);
    }
}