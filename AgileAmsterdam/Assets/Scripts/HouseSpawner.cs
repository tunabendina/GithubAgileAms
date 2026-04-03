using System.Collections.Generic;
using UnityEngine;

public class HouseSpawner : MonoBehaviour
{
    [SerializeField] private List<HerenHuis> _houses;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private int _spacing = 20;

    private void Start()
    {
        for (int i = 0; i < _houses.Count; i++)
        {
            float y = _spawnPoint.position.y;
            float z = _spawnPoint.position.z;
            Vector3 pos = new Vector3(i * _spacing, y, z);
            Instantiate(_houses[i].housePrefab, pos, Quaternion.identity, transform);
        }
    }
}
