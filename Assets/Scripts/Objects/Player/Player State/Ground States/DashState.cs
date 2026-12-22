using UnityEngine;
using System.Collections;
public class DashState : BaseState{
    
    public DashState(PlayerStateMachine currentContext, StateFactory stateFactory)
    :base (currentContext, stateFactory){
        _stateTimer = 0.613f;
        _canTurn = false;
    }

    bool _hasCeilled;

    float horizontalJumpForce;

    float xCoord;
    public override void EnterState()
    {
        xCoord = _ctx.transform.position.x;
        
        _ctx.HitStop(50f, 0.3f);
        

        if(!_ctx.IsAnimating("Respawn", _ctx.Animator)) _ctx.Animator.Play(_ctx.Animations[2].name);
        _ctx.AudioSource.clip = _ctx.AudioClips[0]; 

        _ctx.Rb.gravityScale = _ctx.GravityScale * _ctx.PlayerData.GravityMult;

        _stateTimeCounter = 0f;

        _canTurn = false;

        _ctx.AudioSource.Play();

        _ctx.Rb.linearVelocity = new Vector2(Mathf.Lerp(_ctx.Rb.linearVelocity.x, Mathf.Sign(_ctx.Rb.linearVelocity.x)*horizontalJumpForce, 0.25f), _ctx.Rb.linearVelocity.y);

        if(_ctx.GroundType.canHeadBoost && _hasCeilled){
            _ctx.Rb.linearVelocity = new Vector2(_ctx.Rb.linearVelocity.x* 1.5f, -_ctx.Rb.linearVelocity.y * 1.5f);
            _hasCeilled = false;
            _ctx.Rb.linearVelocity = new Vector2(Mathf.Clamp(_ctx.Rb.linearVelocity.x, -150, 150),_ctx.Rb.linearVelocity.y);   
        }

        HandleJumpStart();
        
    }

    public override void UpdateState(){
        _stateTimeCounter += Time.fixedDeltaTime;

        if (_stateTimeCounter >= _stateTimer/2){
            if(-Mathf.Sign(_ctx.XInput) == Mathf.Sign(_ctx.Rb.linearVelocity.x) 
            && _ctx.XInput != 0 
            && _ctx.Rb.linearVelocity.x!=0){
                _ctx.Rb.linearVelocity += new Vector2(5*_ctx.XInput,0) ;
            }
            

            if(_stateTimeCounter >= _stateTimer*3/4) _canTurn = true;
        }

        if (_ctx.IsSpaced() || _ctx.IsTouchingGround())
        {
            _stateTimeCounter = 100f;
        }

        CheckSwitchState();


        if (_ctx.IsCeilled() && !_hasCeilled && _ctx.JumpPressed){
            _ctx.Rb.linearVelocity = new Vector2(_ctx.Rb.linearVelocity.x* 1.5f, -_ctx.Rb.linearVelocity.y* 1.5f); 
            _ctx.HitStop(0f, 0.2f);
            _hasCeilled = true;
        }

        
        
        if(Mathf.Abs(_ctx.Rb.linearVelocity.x) > 80){
            _ctx.Rb.linearVelocity = new Vector2(Mathf.Lerp(_ctx.Rb.linearVelocity.x, Mathf.Sign(_ctx.Rb.linearVelocity.x)*80, 0.125f), _ctx.Rb.linearVelocity.y);  
        }
    }

    public override void QuitState()
    {
        
        _stateTimeCounter = 100f;
        _canTurn = true;

        _hasCeilled = false;

        _ctx.IsDashing = false;

        Debug.Log($"You Bashed : {Mathf.Abs(xCoord - _ctx.transform.position.x)} Unit");

    }

    public override void CheckSwitchState()
    {
        if(_ctx.IsWalled()){
            if(!_ctx.JumpReleased){
                _ctx.Rb.linearVelocity = new Vector2(0,horizontalJumpForce/5 );
                _ctx.DashCounter = 0;
                _ctx.StartWallJumpComboCoroutine(0.5f);
                _ctx.WallJumpCombo = true;
                SwitchState(_factory.WallJump());
            }

            _stateTimeCounter = 100f;
        }else if(_ctx.DivePressed && _ctx.JumpPressed && _ctx.IsGrounded() && _ctx.XInput != 0){ 
                SwitchState(_factory.Dash());
        }else if(_ctx.DivePressed && _stateTimeCounter >= _stateTimer *90/100 && !_ctx.IsTouchingGround()){
            SwitchState(_factory.Dive());
        }else if(_stateTimeCounter >= _stateTimer){
            if(_ctx.IsTouchingGround()){
                if(_ctx.JumpPressed && _ctx.CanJump()){
                    SwitchState(_factory.JumpStart());
                }else if(_ctx.XInput != 0){
                    SwitchState(_factory.Running());
                }else{
                    SwitchState(_factory.Iddle()); 
                }
            }else{
                if(_ctx.XInput != 0){
                    SwitchState(_factory.Controlling());
                }else{
                    SwitchState(_factory.Fall()); 
                }
            }
        }  
    }

    public override void InitialiseSubState()
    {

    }

    void HandleJumpStart(){

        if(_ctx.StoredVelocity.y < 0){
            _ctx.StoredVelocity = Vector2.zero;
        }

        _ctx.JumpPressed = false;

        _ctx.IsDashing = true;

        _ctx.DashCounter = 100000;

        _ctx.CoyoteCounter = _ctx.CoyoteTime + 1;
        
        _ctx.BufferCounter = 0;
       
        float gravity = Physics2D.gravity.y * _ctx.Rb.gravityScale;

        float verticalJumpForce = Mathf.Sqrt((3 + _ctx.StoredVelocity.y) * -2 * gravity);
        float timeToPeak = verticalJumpForce / Mathf.Abs(gravity);
        float totalTimeInAir = 2 * timeToPeak;
        horizontalJumpForce = ((20) + _ctx.StoredVelocity.x) / totalTimeInAir;

        
        if(_ctx.Rb.linearVelocity.y < 0){
            _ctx.Rb.linearVelocity = new Vector2(_ctx.Rb.linearVelocity.x, 0);
        }
        
        float adhesion = _ctx.GroundType.adhesion > 1 ? 1f : _ctx.GroundType.adhesion;
        _ctx.Rb.linearVelocity = new Vector2((horizontalJumpForce * _ctx.XInput + _ctx.Rb.linearVelocity.x) * adhesion, verticalJumpForce + _ctx.Rb.linearVelocity.y);  

    }




}