using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlaneController playerMovement;
    [SerializeField] private Waypoint[] aiMovemnt;
    [SerializeField] private GameObject three;
    [SerializeField] private GameObject two;
    [SerializeField] private GameObject one;
    [SerializeField] private GameObject survive;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CountDownRender());
    }

    private IEnumerator CountDownRender()
    {
        yield return new WaitForSeconds(1f);
        three.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        three.gameObject.SetActive(false);
        two.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        two.gameObject.SetActive(false);
        one.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        one.gameObject.SetActive(false);
        survive.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        survive.gameObject.SetActive(false);

        aiMovemnt[0].enabled = true;
        aiMovemnt[1].enabled = true;
        aiMovemnt[2].enabled = true;
        playerMovement.enabled = true;


    }


}
