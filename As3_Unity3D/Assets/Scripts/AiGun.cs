using UnityEngine;
using System.Collections;

public class AiGun : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform[] gunTips;
    [SerializeField] private float fireRate = 0.8f;

    private bool isShooting = false;
    private Coroutine shootingCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartShooting();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StopShooting();
        }
    }

    private void StartShooting()
    {
        if (isShooting) return;

        isShooting = true;
        shootingCoroutine = StartCoroutine(ShootRoutine());
    }

    private void StopShooting()
    {
        if (!isShooting) return;

        isShooting = false;
        if (shootingCoroutine != null)
            StopCoroutine(shootingCoroutine);
    }

    private IEnumerator ShootRoutine()
    {
        while (isShooting)
        {
            foreach (Transform gun in gunTips)
            {
                Instantiate(bulletPrefab, gun.position, gun.rotation * Quaternion.Euler(0, 180, 0));
            }

            yield return new WaitForSeconds(fireRate);
        }
    }
}
