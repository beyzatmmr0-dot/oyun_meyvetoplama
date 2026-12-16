using UnityEngine;

public class SepetHareket : MonoBehaviour
{
    public float hiz = 8f;

    void Update()
    {
        float yon = Input.GetAxisRaw("Horizontal");
        float yeniX = transform.position.x + yon * hiz * Time.deltaTime;
        yeniX = Mathf.Clamp(yeniX, -7.5f, 7.5f);
        transform.position = new Vector3(yeniX, transform.position.y, 0);
    }
}