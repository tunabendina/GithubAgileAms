using UnityEngine;
using System.Collections.Generic;

public class ChoicePoint : MonoBehaviour
{
    [SerializeField] private string _choicePointName;
    [SerializeField] private List<PathOption> _pathOptions = new ();
    [SerializeField] private float _gizmoRadius = 1f;

    [System.Serializable]
    public class PathOption
    {
        public string optionName;
        public Transform targetPoint;
        public string description;
    }

    public string ChoicePointName => _choicePointName;
    public List<PathOption> PathOptions => _pathOptions;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ChoicePointManager.Instance.TriggerChoicePoint(this);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _gizmoRadius);
    }
}
