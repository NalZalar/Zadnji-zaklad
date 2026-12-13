using System.Collections;

using UnityEngine;

public class IzvirRoparjev : MonoBehaviour
{
    [SerializeField] private float hitrostIzvira = 1f;
    [SerializeField] private GameObject[] Roparji;
    [SerializeField] private bool aktiven = true;
    void Start()
    {
        StartCoroutine(Izvir());
    }
    private IEnumerator Izvir()
    {
        WaitForSeconds pavza = new WaitForSeconds(hitrostIzvira);
        while (aktiven)
        {
            yield return pavza;
            int rand = Random.Range(0 , Roparji.Length);
            GameObject novRopar = Roparji[rand];
            Instantiate(novRopar , transform.position , Quaternion.identity);
        }
    }
}