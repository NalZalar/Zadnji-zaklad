using UnityEngine;

public class Zaklad : MonoBehaviour
{
    [SerializeField] private int maxZivljenje = 100;
    public int maxZivljenjeRead => maxZivljenje;
    private int preostaloZivljenje;
    public int preostaloZivljenjeRead => preostaloZivljenje;
    public bool jeUnicen {get; private set;} = false;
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
            jeUnicen = true;
            Debug.Log("Konec igre");
        }
    }

    public void dmgtest()
    {
        IzgubaZivljenj(10);
    }
}
