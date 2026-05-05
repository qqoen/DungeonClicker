using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocationsDatabase", menuName = "Scriptable Objects/LocationsDatabase")]
public class LocationsDatabase : ScriptableObject
{
    [SerializeField] private List<LocationData> _locations;
    public IEnumerable<LocationData> Locations => _locations;

    [Serializable]
    public class LocationData
    {
        [SerializeField] private string _id;
        public string Id => _id;

        [SerializeField] private string _name;
        public string Name => _name;

        [SerializeField] private Sprite _bg;
        public Sprite Background => _bg;

        [SerializeField] private int _price;
        public int Price => _price;
    }
}
