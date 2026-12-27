using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingWater : MonoBehaviour
{
    [SerializeField] ParticleSystem _particleSystem;
    [SerializeField] BoxCollider2D _collider;

    [SerializeField] Vector2 _direction;
    [SerializeField] float _speed;

     [SerializeField] LayerMask _waterLayer;

    public float Speed { set { _speed = value; } }

    public float X { set { _direction.x = value; } }
    public float Y { set { _direction.y = value; } }

    public float Height { set {
            Vector2 Size = new Vector2(_collider.size.x, value/16);
            _collider.size = Size;
            transform.position -= new Vector3(0, value / 16f / 2f);
        } }

    public float Width
    {
        set
        {
            Vector2 Size = new Vector2(value/16, _collider.size.y);
            _collider.size = Size;
            transform.position += new Vector3(value / 16f / 2f, 0);
        }
    }



    void OnValidate()
    {
        var shape = _particleSystem.shape;
        shape.scale = _collider.size;
        shape.position = _collider.offset;

        var vel = _particleSystem.velocityOverLifetime;
        Vector3 dir = _direction.normalized * (-Mathf.Exp(2.3f-_speed/10f) + 10);
        vel.x = dir.x;
        vel.y = dir.y;
        vel.orbitalXMultiplier = 0;

        var em = _particleSystem.emission;
        if(_speed != 0 || _direction == Vector2.zero){
            em.rateOverTime = -Mathf.Pow(1f/2f,(_speed-355.49841f)/58) + 70;
        }else{
            em.rateOverTime = 1;
            vel.y = 2;
            vel.orbitalYMultiplier = -0.2f;
            vel.orbitalXMultiplier = -0.2f;

        }

        var trigger = _particleSystem.trigger;

        // Helper: Add collider if not already present
        void AddColliderIfNotExists(Component col)
        {
            if (col == null) return;

            bool alreadyAdded = false;
            for (int i = 0; i < trigger.colliderCount; i++)
            {
                if (trigger.GetCollider(i) == col)
                {
                    alreadyAdded = true;
                    break;
                }
            }

            if (!alreadyAdded)
            {
                trigger.AddCollider(col);
            }
        }

        // Add this object's own collider
        AddColliderIfNotExists(_collider);

        // Add Water object's CompositeCollider2D
        var compCollObj = GameObject.Find("Water");
        if (compCollObj != null)
        {
            var compColl = compCollObj.GetComponent<CompositeCollider2D>();
            AddColliderIfNotExists(compColl);
        }

        _direction.Normalize();
    }

    // Update is called once per frame
    void OnTriggerStay2D(Collider2D collider)
    {
        if(collider.IsTouchingLayers(_waterLayer))
        {
            StartCoroutine(AddforceAtEndOfFrame(collider.attachedRigidbody, _direction * _speed));
        }
    }

    IEnumerator AddforceAtEndOfFrame(Rigidbody2D rb, Vector2 force){
        yield return new WaitForEndOfFrame();
        rb.linearVelocity += force * Time.fixedDeltaTime ;
    }


}
