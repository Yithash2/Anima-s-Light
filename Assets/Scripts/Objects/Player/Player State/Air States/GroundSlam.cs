using UnityEngine;

public class GroundSlamState : BaseState
{public GroundSlamState(PlayerStateMachine currentContext, StateFactory stateFactory)
    :base (currentContext, stateFactory){
        _stateTimer = 1;
    }

    float initialVelocity;

    public override void EnterState()
    {
        //_ctx.divePressed = false;
        
        _ctx._camera.IsDiving = true;
        if(!_ctx.IsAnimating("Respawn", _ctx.Animator)) _ctx.Animator.Play(_ctx.Animations[5].name);

        _ctx.AudioSource.clip = _ctx.AudioClips[1];

        _ctx.AudioSource.loop = true;

        _ctx.AudioSource.Play();

        _ctx.Rb.gravityScale = _ctx.GravityScale * _ctx.PlayerData.GroundSlamMult;

        if(Mathf.Abs(_ctx.Rb.linearVelocity.x) < 40){
            initialVelocity = _ctx.Rb.linearVelocity.x * 2f;
        }else if(Mathf.Abs(_ctx.Rb.linearVelocity.x) > 80){
            initialVelocity = _ctx.Rb.linearVelocity.x * 0.75f;
        }else{
            initialVelocity = _ctx.Rb.linearVelocity.x;
        }

        _ctx.Rb.linearVelocity = new Vector2(_ctx.Rb.linearVelocity.x, -_ctx.PlayerData.ClampedVelocity/2);

    }

    public override void UpdateState(){



        _ctx.Rb.linearVelocity = new Vector2(_ctx.PlatformVelocityX, Mathf.Clamp(_ctx.Rb.linearVelocity.y, -Mathf.Abs(_ctx.PlayerData.ClampedVelocity * 2 - _ctx.PlatformVelocityY), 0));  

        CheckSwitchState();

    }

    public override void QuitState()
    {
        if(_ctx.XInput != 0)_ctx.Rb.linearVelocity = new Vector2(initialVelocity, _ctx.Rb.linearVelocity.y/2);

        _stateTimeCounter = 0;

        _ctx._camera.IsDiving = false;

        _ctx.Rb.gravityScale = _ctx.GravityScale;

        _ctx.AudioSource.loop = false;
    }

    public override void CheckSwitchState()
    {

        if (_ctx.IsGrounded())
        {
            _stateTimeCounter = 2;
            
            if (_ctx.XInput != 0 && _ctx.JumpPressed)
            {
                if (_ctx.IsSpaced())
                    SwitchState(_factory.SeaDash());
                else
                    SwitchState(_factory.Dash());
            }
            
            _ctx.AudioSource.loop = false;

            _ctx.AudioSource.clip = _ctx.AudioClips[2];

            _ctx.AudioSource.Play();
            
            _currentSuperState.InitialiseSubState();

            return;
        }

        if (_ctx.XInput != 0 && _ctx.JumpPressed && _ctx.CanDashInAir())
        {
            SwitchState(_factory.Dash());
        }else if (_ctx.JumpPressed && _ctx.CanJump()){
            SwitchState(_factory.JumpStart());
        }
        
        if (!(_ctx.DivePerformed || _ctx.divePressed))
        {
            _stateTimeCounter = 1;
            if (_ctx.XInput == 0)
            {
                SwitchState(_factory.Fall());
            }
            else
            {
                SwitchState(_factory.Controlling());
            }
            return;
        }  
    }
    
    public override void InitialiseSubState(){}
}
