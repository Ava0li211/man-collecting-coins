using UnityEngine;

public class Generatorius : MonoBehaviour
{
    public GameObject platforma;
    public GameObject moneta;
    public Transform zaidejas;
    private float atstumas = 10f; // Kurioje vietoje generuoti naują platformą

    void Update()
    {
        transform.Rotate(0, 0, 100 * Time.deltaTime);
        // Tikriname, ar žaidėjas priartėjo prie generavimo zonos
        if (zaidejas.position.x > atstumas - 15f)
        {
            GeneruotiParkura();
            atstumas += 8f; // Padidinome atstumą tarp platformų, kad būtų sunkesni šuoliai
        }
    }

    void GeneruotiParkura()
    {
        // 1. Atsitiktinis aukštis
        float aukstis = Random.Range(-2f, 3f);
        Vector3 pozicija = new Vector3(atstumas, aukstis, 0);

        // 2. Atsitiktinis pasukimas
        float pasukimas = Random.Range(-20f, 20f);
        Quaternion rotacija = Quaternion.Euler(0, 0, pasukimas);

        // 3. Sukuriame platformą
        GameObject naujaPlatforma = Instantiate(platforma, pozicija, rotacija);

        // 4. MONETOS IŠMĖTYMAS:
        // Paimame platformos plotį (tarkime, tavo platforma yra 3 vienetų ilgio)
        // Random.Range(-1f, 1f) leis monetai atsirasti kažkur ant platformos ribų
        float atsitiktinisOffset = Random.Range(-1.2f, 1.2f);

        // Sukuriame monetą: X koordinatė yra platformos X + atsitiktinis skaičius
        Vector3 monetosPozicija = new Vector3(atstumas + atsitiktinisOffset, aukstis + 1.2f, 0);

        Instantiate(moneta, monetosPozicija, Quaternion.identity);
    }
}