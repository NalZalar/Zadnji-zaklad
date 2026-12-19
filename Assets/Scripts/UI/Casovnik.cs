using TMPro;
using UnityEngine;

public class Casovnik : MonoBehaviour
{
    [SerializeField] private TMP_Text prikazCasovnika;
    private Zaklad zaklad;
    private float pretecenCas;
    
    void Awake()
    {
        GameObject zakladObjekt = GameObject.FindGameObjectWithTag("Zaklad");
        zaklad = zakladObjekt.GetComponent<Zaklad>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!zaklad.jeUnicen)
        {
            pretecenCas += Time.deltaTime;
        }
        int sekunde = Mathf.FloorToInt(pretecenCas);
        prikazCasovnika.text = $"{sekunde / 60:00}:{sekunde % 60:00}";
    }
}
