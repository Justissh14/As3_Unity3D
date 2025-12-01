using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform[] gunTips;
    [SerializeField] private float fireRate = 0.8f; 

    private bool isShooting = false;
    private Coroutine shootingCoroutine;
    
    private void FixedUpdate()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            if (!isShooting)
            {
                isShooting = true;
                shootingCoroutine = StartCoroutine(ShootRoutine());
                AudioManager.Instance.PlaySound("Shoot", true);
            }
        }
        else
        {
            if (isShooting)
            {
                AudioManager.Instance.StopSound();
                isShooting = false;
                if (shootingCoroutine != null)
                    StopCoroutine(shootingCoroutine);
            }
        }
    }

    private IEnumerator ShootRoutine()
    {
        while (isShooting)
        {
            
            foreach (Transform gun in gunTips)
            {
                Instantiate(bulletPrefab, gun.position, gun.rotation * Quaternion.Euler(0f, 180f, 0f));
            }

            yield return new WaitForSeconds(fireRate);
        }
    }
}
