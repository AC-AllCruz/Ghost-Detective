using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class UVDetect : MonoBehaviour
{
    [SerializeField] private FlashlightController FlashlightController;

    [Header("UV Settings")]
    [SerializeField] private float uvRange = 15f;
    [SerializeField] private float uvAngle = 45f;

    private readonly List<GhostController> affectedGhosts = new List<GhostController>();

    private void Update()
    {
        if (!FlashlightController.IsUVActive())
        {
            ClearAllGhost();
            return;
        }
        DetectGhosts();
    }
    private void DetectGhosts()
    {
        HashSet<GhostController> currentFrameGhosts = new HashSet<GhostController>();

        Collider[] hits = Physics.OverlapSphere(transform.position, uvRange);

        foreach (Collider hit in hits)
        {
            GhostController ghost = hit.GetComponentInParent<GhostController>();

            if (ghost == null) continue;

            Vector3 dirToGhost = (ghost.transform.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, dirToGhost);
            if (angle <= uvAngle * 0.5f)
            {
                ghost.ApplyUV();
                currentFrameGhosts.Add(ghost);
            }
        }
        foreach (GhostController ghost in affectedGhosts)
        {
            if(ghost == null) continue;
            if (!currentFrameGhosts.Contains(ghost))
            {
                ghost.RemoveUV();
            }
        }
        
        affectedGhosts.Clear();

        foreach (GhostController ghost in currentFrameGhosts)
        {
            affectedGhosts.Add(ghost);
        }
        
    }

    private void ClearAllGhost()
    {
        foreach (var ghost in affectedGhosts)
        {
            if(ghost != null)
            {
                ghost.RemoveUV();
            }
        }
        affectedGhosts.Clear();
    }


    private void DrawUVCone()
    {
        Vector3 leftBoundary = Quaternion.Euler(0, -uvAngle * 0.5f, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, uvAngle * 0.5f, 0) * transform.forward;

        Gizmos.color = Color.cyan;

        Gizmos.DrawRay(transform.position, leftBoundary * uvRange);
        Gizmos.DrawRay(transform.position, rightBoundary * uvRange);

        Gizmos.color = Color.blue;

        Gizmos.DrawRay(transform.position, transform.forward * uvRange);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, uvRange);
        DrawUVCone();
    }
}
