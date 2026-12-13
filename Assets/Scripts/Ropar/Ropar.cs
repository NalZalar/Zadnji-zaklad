using UnityEngine;

public class Ropar : MonoBehaviour
{
    private Transform tarca;
    [SerializeField] private float hitrostPremika = 5f;
    [SerializeField] private float doseg = 0.7f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject zaklad = GameObject.FindGameObjectWithTag("Zaklad");
        tarca = zaklad.transform;
    }

    void FixedUpdate()
    {
        Vector2 smer = (Vector2)tarca.position - rb.position;
        if(smer.magnitude <= doseg)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = smer.normalized * hitrostPremika;
    }
}
