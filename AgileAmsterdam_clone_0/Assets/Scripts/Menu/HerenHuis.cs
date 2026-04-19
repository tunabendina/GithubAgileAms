using UnityEngine;

[CreateAssetMenu(fileName = "HerenHuis", menuName = "Scriptable Objects/HerenHuis")]
public class HerenHuis : ScriptableObject
{
    [SerializeField] private string _houseName;
    [SerializeField] private GameObject _housePrefab;
    
    public GameObject housePrefab { get { return _housePrefab; } private set { housePrefab = value;} }
}
