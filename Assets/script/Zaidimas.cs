using UnityEngine;
using UnityEngine.UI;

public class Zaidimas : MonoBehaviour
{
    public float greitis = 7f;
    public float suolioJega = 12f;
    public Text taskuTekstas;
    private int taskai = 0;
    private Rigidbody2D rb;

    public AudioSource suolioGarsas;
    public AudioSource rinkimoGarsas;
    public AudioSource zingsniuGarsas; // Įdėk AudioSource su žingsnių garsu

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Judėjimas
        float ejimas = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(ejimas * greitis, rb.velocity.y);

        // Žingsnių garsas (PATAISYTA: naudojame PlayOneShot)
        if (Mathf.Abs(ejimas) > 0.1f && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            if (!zingsniuGarsas.isPlaying)
            {
                // PlayOneShot leidžia garsui groti sklandžiau
                zingsniuGarsas.PlayOneShot(zingsniuGarsas.clip);
            }
        }
        else
        {
            zingsniuGarsas.Stop();
        }

        // Šuolis
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            rb.velocity = Vector2.up * suolioJega;
            suolioGarsas.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D kitas)
    {
        // PATAISYTA: naudojame CompareTag, kas yra saugiau
        if (kitas.CompareTag("Coin"))
        {
            taskai++;
            if (taskuTekstas != null)
            {
                taskuTekstas.text = "Taškai: " + taskai;
            }

            // Garsas paleidžiamas prieš sunaikinant objektą
            rinkimoGarsas.Play();

            Destroy(kitas.gameObject);
        }
    }
}