using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Zivljenje : MonoBehaviour
{
    [SerializeField] private Slider zivljenje;
    [SerializeField] private Zaklad zaklad;
    [SerializeField] private TMP_Text prikazZivljenja;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        zivljenje.maxValue = zaklad.maxZivljenjeRead;
    }

    // Update is called once per frame
    void Update()
    {
        int trenutnoZivljenje = zaklad.preostaloZivljenjeRead;
        zivljenje.value = trenutnoZivljenje;
        prikazZivljenja .text = $"{trenutnoZivljenje}";
    }
}
