    using UnityEngine;
using System.Collections.Generic;

public class ChoicePoint : MonoBehaviour
{
    [SerializeField] private string _choicePointName;
    [SerializeField] private List<PathOption> _pathOptions = new List<PathOption>();
    private bool _hasBeenVisited = false;

    [System.Serializable]
    public class PathOption
    {
        public string optionName;
        public Transform targetPoint; // Where this choice leads
        public string description; // UI description for players
    }

    public string ChoicePointName => _choicePointName;
    public List<PathOption> PathOptions => _pathOptions;
    public bool HasBeenVisited => _hasBeenVisited;

    private void OnTriggerEnter(Collider other)
    {
        if (!_hasBeenVisited && other.CompareTag("Player"))
        {
            _hasBeenVisited = true;
            ChoicePointManager.Instance.TriggerChoicePoint(this);
        }
    }

    public void ResetVisit()
    {
        _hasBeenVisited = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}
