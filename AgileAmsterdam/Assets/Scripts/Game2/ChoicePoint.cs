using UnityEngine;
using System.Collections.Generic;

public class ChoicePoint : MonoBehaviour
{
    [SerializeField] private string _choicePointName;
    [SerializeField] private List<PathOption> _pathOptions = new ();
    [SerializeField] private float _gizmoRadius = 1f;
    private bool _hasBeenVisited = false;

    [System.Serializable]
    public class PathOption
    {
        public string optionName;
        public Transform targetPoint;
        public string description;
    }

    public string ChoicePointName => _choicePointName;
    public List<PathOption> PathOptions => _pathOptions;

    //HasBeenVisited can be removed if we want players to be able to trigger the same choice point multiple times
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
        Gizmos.DrawWireSphere(transform.position, _gizmoRadius);
    }
}
