using UnityEngine;
using System;
using System.Collections.Generic;

public class ChoicePointManager : MonoBehaviour
{
    public static ChoicePointManager Instance { get; private set; }

    public event Action<ChoicePoint> OnChoicePointReached;

    private Dictionary<string, ChoicePoint> _choicePoints = new Dictionary<string, ChoicePoint>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ChoicePoint[] choicePoints = UnityEngine.Object.FindObjectsByType<ChoicePoint>(FindObjectsSortMode.None);
        Debug.Log($"Found {choicePoints.Length} ChoicePoint objects");
        
        foreach (ChoicePoint point in choicePoints)
        {
            Debug.Log($"Registering: {point.ChoicePointName} (Active: {point.gameObject.activeSelf}, Scene: {point.gameObject.scene.name})");
            _choicePoints[point.ChoicePointName] = point;
        }
        Debug.Log($"Registered {_choicePoints.Count} choice points in dictionary");
    }

    public void TriggerChoicePoint(ChoicePoint choicePoint)
    {
        Debug.Log($"Choice Point Reached: {choicePoint.ChoicePointName}");
        OnChoicePointReached?.Invoke(choicePoint);
    }

    public void ResetAllChoicePoints()
    {
        foreach (var point in _choicePoints.Values)
        {
            point.ResetVisit();
        }
    }
}
