using UnityEngine;
using Unity.Mathematics;
public class Hand : MonoBehaviour
{
    [SerializeField] SrikesCount SrikesCount;
    [SerializeField] Rigidbody2D rb;
    public bool IsRight;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("DummyHead"))
        {
          float force = collision.relativeVelocity.magnitude;
          if(force < 1 || timer < 1) return;
           
          timer = 0;
          if(IsRight)
          SrikesCount.RightStrike(force);

          if(!IsRight)
          SrikesCount.LeftStrike(force);
        }
    }

}
