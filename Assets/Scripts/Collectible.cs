using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] float spinSpeed = 90f;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() == null) return;

        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null) gm.CollectItem();

        Destroy(gameObject);
    }
}
