using UnityEngine;

public class Zaklad : MonoBehaviour
{
    [SerializeField] private int maxZivljenje = 100;
    private int preostaloZivljenje;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        preostaloZivljenje = maxZivljenje;
    }

    public void IzgubaZivljenj(int skoda)
    {
        preostaloZivljenje -= skoda;
        if(preostaloZivljenje <= 0)
        {
            preostaloZivljenje = 0;
            Debug.Log("Konec igre");
        }
    }
}
