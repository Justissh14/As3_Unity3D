using System.Collections;
using UnityEngine;

public class ExplosionVFX : MonoBehaviour
{
    [SerializeField] private GameObject explosionVFXPrefab;
    [SerializeField] private Transform explosionPoint;


    public void TriggerExplosion(float delay = 2f)
    {
        StartCoroutine(DestroyAfterDelay(delay));
    }

    IEnumerator DestroyAfterDelay(float delay)
    {
       GameObject obj = Instantiate(explosionVFXPrefab, explosionPoint.position, Quaternion.identity);
        yield return new WaitForSeconds(delay);
        Destroy(obj);
    }

    
}
