using System;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotateSpeed = 5f;
    [SerializeField] private float bankAngle = 30f;
    [SerializeField] private bool invertForward = true;

    private int index = 0;

    void Update()
    {
        if (points.Length == 0) return;

        Vector3 dir = (points[index].position - transform.position).normalized;
        if (dir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(invertForward ? -dir : dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            Vector3 localDir = transform.InverseTransformDirection(dir);
            float roll = Mathf.Clamp(-localDir.x * bankAngle, -bankAngle, bankAngle);
            transform.rotation *= Quaternion.Euler(0f, 0f, roll);
        }

        transform.position = Vector3.MoveTowards(transform.position, points[index].position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, points[index].position) < 0.1f)
            index = (index + 1) % points.Length;
    }

    private void OnDrawGizmos()
    {
        if (points == null || points.Length < 2) return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < points.Length; i++)
        {
            Transform a = points[i];
            Transform b = points[(i + 1) % points.Length];
            Gizmos.DrawSphere(a.position, 0.2f);
            Gizmos.DrawLine(a.position, b.position);
        }
    }
}
