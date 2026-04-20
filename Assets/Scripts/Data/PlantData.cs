using UnityEngine;

namespace Data
{
    [CreateAssetMenu(menuName = "Plant")]
    public class PlantData : ScriptableObject
    {
        public string plantName;
        public int nutritionalValue;
        public int difficulty;
        public float timeToHarvest;
        public float timeToDie;
        public float minWater;
        public float maxWater;
        public float speedConsumeWater;
        public Sprite sprite;
        public GameObject prefab;
    }
}