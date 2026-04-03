using System.Collections.Generic;
using UnityEngine;

public class HouseSpawner : MonoBehaviour
{
    [SerializeField] private List<HerenHuis> _houses;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _spacing = 1f;

    private void Start()
    {
        float totalHousesWidth = (_houses.Count -1) * _spacing;
        float offset = -totalHousesWidth / 2f;

        for (int i = 0; i < _houses.Count; i++)
        {
            float x = offset + i * _spacing;
            float y = _spawnPoint.position.y;
            float z = _spawnPoint.position.z;
            
            Vector3 pos = new Vector3(x, y, z);
            Instantiate(_houses[i].housePrefab, pos, Quaternion.identity, transform);
        }
    }
}
