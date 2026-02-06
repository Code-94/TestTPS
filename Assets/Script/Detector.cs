using System;
using UnityEngine;

public class Detector : MonoBehaviour
{
    [SerializeField] private float _radius;

    [SerializeField] private LayerMask _layer;

    public bool isTouched;
    private readonly Collider[] hits =  new Collider[] {};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int hitCounts = Physics.OverlapSphereNonAlloc(transform.position, _radius,hits, _layer);
        isTouched = hitCounts > 0;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = isTouched ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
