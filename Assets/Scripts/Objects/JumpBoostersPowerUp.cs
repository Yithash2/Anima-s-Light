using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
#endif

public class JumpBoostersPowerUp : MonoBehaviour
{
    [SerializeField] SpriteRenderer SpriteRenderer;
    [SerializeField] Sprite ActivatedSprite;
    [SerializeField] Sprite DesactivatedSprite;

    public string playerTag;
    public float JumpTime = 2f;
    public float ResetTime;

    private PlayerStateMachine Player;
    private bool _isActivated = true;
    private float _jumpCounter = 0f;
    private bool _playerDetected;
    private float resetCounter = 0f;
    private CircleCollider2D _collider;
    private float _radius;
    private bool _playerBeenAbove;

    void Start()
    {
        Player = PlayerStateMachine.Instance;
        _collider = GetComponent<CircleCollider2D>();
        _radius = _collider.radius;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag(playerTag) && _isActivated)
        {
            //Player.JumpPressedBufferCounter = 0;
            _playerDetected = true;
            Player.JumpCount = 0;
            _jumpCounter = 0;

            CheckIfJumped();
        }
    }

    /*void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.CompareTag(playerTag) && _isActivated)
        {
            if(collider.bounds.min.y > transform.position.y) _playerBeenAbove = true;
            
            
        }
    }*/

    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player") && _isActivated)
        {
            if (_playerDetected)
            {
                CheckIfJumped();
                
                _playerDetected = false;
                Player.JumpCount = 1;
            }
            
        }
    }
    


    void Update()
    {
        if (!_isActivated)
        {
            if (Player.tag == "Respawn")
            {
                resetCounter = ResetTime + 1;
                ActivatePowerUp();
            }
            else if (resetCounter < ResetTime)
            {
                resetCounter += Time.deltaTime;
                SpriteRenderer.sprite = DesactivatedSprite;
            }
            else
            {
                ActivatePowerUp();
            }
        }
        else
        {
            resetCounter = 0f;

            CheckIfJumped();
        }
    }

    void CheckIfJumped()
    {
        if (_playerDetected)
        {
            if (_jumpCounter < JumpTime)
            {
                _jumpCounter += Time.deltaTime;
                if (Player.JumpCount > 0)
                {
                    Player.transform.position = new Vector3(Player.transform.position.x, transform.position.y, 0);
                    DeActivatePowerUp();
                    _playerDetected = false;
                    Player.JumpCount = 1;
                }
                else
                {
                    Player.CoyoteCounter = 0;
                }
            }
            else
            {
                _playerDetected = false;
                Player.JumpCount = 1;
            }
        }
    }

    void ActivatePowerUp()
    {
        _isActivated = true;
        SpriteRenderer.sprite = ActivatedSprite;
    }

    void DeActivatePowerUp()
    {
        _jumpCounter = JumpTime;
        _isActivated = false;
        SpriteRenderer.sprite = DesactivatedSprite;
    }

    void UpdateColliderRadius()
    {
        if (Vector2.Distance(Player.transform.position, transform.position) <= 35)
        {
            _collider.radius = Player.Rb.linearVelocity.y <= 0
                ? Mathf.Sqrt((1 / 160f) * (-Player.Rb.linearVelocity.y)) + _radius
                : _radius;
        }
        else
        {
            _collider.radius = _radius;
        }
    }

    void OnDrawGizmos()
    {
        #if UNITY_EDITOR
            Handles.Label(transform.position + new Vector3(0, 4, 0), _jumpCounter.ToString());
        #endif
    }
}
