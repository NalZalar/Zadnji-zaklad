using UnityEngine;
using UnityEngine.InputSystem;

public class PremikIgralca : MonoBehaviour
{
    [SerializeField] private float hitrostPremika = 5f;
    private Rigidbody2D rb;
    private Vector2 vnosPremika;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = vnosPremika * hitrostPremika;
    }

    public void Premik(InputAction.CallbackContext context)
    {
       vnosPremika = context.ReadValue<Vector2>();
    }
}
