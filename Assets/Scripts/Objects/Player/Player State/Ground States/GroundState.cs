using System.Runtime.CompilerServices;
using UnityEngine;

public class GroundState : BaseState{

    public GroundState(PlayerStateMachine currentContext, StateFactory stateFactory)
    :base (currentContext, stateFactory){
        _isRootState = true;
    }
    
    public override void EnterState()
    {
        _ctx.IsJumping = false;
        
        _ctx.JumpCount = 0;
        
        _ctx.IsWallJumping = false;

        if (_currentSubState != null)
            _currentSubState.CheckSwitchState();


        if(!_ctx.IsAnimating("Respawn", _ctx.Animator)) _ctx.Animator.Play(_ctx.Animations[0].name);

        _ctx.Rb.gravityScale = _ctx.GravityScale;
        _ctx.DashCounter = 100 ;
        _ctx.AirDashNumber = 0;

        _ctx.JumpPressedBufferCounter = 0;

    }

    public override void UpdateState(){

        CheckSwitchState();

       
    }


    public override void QuitState()
    {
        _ctx.JumpCount = 1;
    }

    public override void CheckSwitchState()
    {
        if(_ctx.IsSpaced()){
            SwitchState(_factory.Wet());
        }else if(!_ctx.IsGrounded()){
            SwitchState(_factory.Normal());
        }
    }

    public override void InitialiseSubState()
    {   
        if(_ctx.DashInput){
            SetSubState(_factory.Dash());
        }else if(_ctx.JumpPressed && _ctx.CanJump()){
            SetSubState(_factory.JumpStart());
        }else if(_ctx.XInput != 0){
            SetSubState(_factory.Running());
        }else{
            SetSubState(_factory.Iddle());
        }
        
    }
}