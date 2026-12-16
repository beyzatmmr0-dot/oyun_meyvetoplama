using UnityEngine;

public class MeyveDusme : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -6f)
        {
            YukariTasi();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name == "sepet")
        {
            YukariTasi();
        }
    }

    void YukariTasi()
    {
        float x = Random.Range(-7f, 7f);
        transform.position = new Vector3(x, 6f, 0);
        GetComponent<Rigidbody2D>().velocity = Vector2.zero;
    }
}
