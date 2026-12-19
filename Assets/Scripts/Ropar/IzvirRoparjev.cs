using System.Collections;

using UnityEngine;

public class IzvirRoparjev : MonoBehaviour
{
    [SerializeField] private float hitrostIzvira = 1f;
    [SerializeField] private GameObject[] Roparji;
    [SerializeField] private bool aktiven = true;
    [SerializeField] private float minZunaj = 1.5f;
    [SerializeField] private float maxZunaj = 4f;
    [SerializeField] private int maxZivih = 10;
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
            int stZivih = FindObjectsByType<Ropar>().Length;
            if(stZivih >= maxZivih)
            {
                continue;
            }
            int rand = Random.Range(0 , Roparji.Length);
            GameObject novRopar = Roparji[rand];
            Instantiate(novRopar , NakljucnaLokacija() , Quaternion.identity);
        }
    }

    private Vector2 NakljucnaLokacija()
    {
        Camera kamera = Camera.main;
        float zunaj = Random.Range(minZunaj, maxZunaj);
        float halfHeight = kamera.orthographicSize + zunaj;
        float halfWidth = kamera.orthographicSize * kamera.aspect + zunaj;
        Vector2 center = kamera.transform.position;
        switch (Random.Range(0, 4))
        {
            case 0:
                return center + new Vector2(Random.Range(-halfWidth, halfWidth), -halfHeight);
            case 1:
                return center + new Vector2(Random.Range(-halfWidth, halfWidth), halfHeight);
            case 2:
                return center + new Vector2(-halfWidth, Random.Range(-halfHeight, halfHeight));
            default:
                return center + new Vector2(halfWidth, Random.Range(-halfHeight, halfHeight));
        }
    }
}