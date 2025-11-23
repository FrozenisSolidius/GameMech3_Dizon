using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HatManager : MonoBehaviour
{
    [System.Serializable]
    public class CategoryManager
    {
        public string categoryName;
        public GameObject[] items;
        [HideInInspector] public int currentIndex = 0;

        public void SetActiveItem(int index)
        {
            
            if (index < 0 || index > 3) return;

           
            foreach (GameObject item in items)
            {
                if (item != null) item.SetActive(false);
            }

            // default state to have blank avatar ye
            if (index > 0 && index <= items.Length)
            {
                items[index - 1].SetActive(true);
            }

            currentIndex = index;
        }

        public void CycleNext()
        {
            int nextIndex = (currentIndex + 1) % 4;
            SetActiveItem(nextIndex);
        }

        public void CyclePrevious()
        {
            int prevIndex = (currentIndex - 1 + 4) % 4;
            SetActiveItem(prevIndex);
        }

        public string GetCurrentSelection()
        {
            string[] options = { "None", "Style 1", "Style 2", "Style 3" };
            return options[currentIndex];
        }
    }

    public CategoryManager helmManager;
    public CategoryManager faceManager;
    public CategoryManager oculusManager;
    public CategoryManager gearManager;

    void Start()
    {
        // Initialize all categories to default state
        helmManager.SetActiveItem(0);
        faceManager.SetActiveItem(0);
        oculusManager.SetActiveItem(0);
        gearManager.SetActiveItem(0);
    }

    // absolute spaghetti
    public void NextHelm() { helmManager.CycleNext(); }
    public void PreviousHelm() { helmManager.CyclePrevious(); }

    public void NextFace() { faceManager.CycleNext(); }
    public void PreviousFace() { faceManager.CyclePrevious(); }

    public void NextOculus() { oculusManager.CycleNext(); }
    public void PreviousOculus() { oculusManager.CyclePrevious(); }

    public void NextGear() { gearManager.CycleNext(); }
    public void PreviousGear() { gearManager.CyclePrevious(); }
}