using System;
using System.Collections.Generic;
using UnityEngine;

public class StagCreate : MonoBehaviour
{
    [SerializeField] private Dictionary<GameObject, Transform> stages_;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var pair in stages_)
        {
            Transform transform = Instantiate(pair.Key).gameObject.transform;
            transform.position = pair.Value.position;
            transform.rotation = pair.Value.rotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
