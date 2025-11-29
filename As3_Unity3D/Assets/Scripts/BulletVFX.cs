using System.Collections;
using UnityEngine;

public class BulletVFX : MonoBehaviour
{
    [SerializeField] private float lifetime;

    private void OnEnable()
    {
       StartCoroutine(DestroyObjAfter(lifetime));
    }

    IEnumerator DestroyObjAfter(float lifetime)
    {
        yield return new WaitForSeconds(lifetime);
        Destroy(gameObject);
    }
}
