using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Objects
{
    public class VirtualCamera : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera virtualCamera;
        [SerializeField] private CinemachineConfiner2D virtualConfiner;

        private void Start()
        {
            virtualCamera.Follow = virtualCamera.Follow ? virtualCamera.Follow :  PlayerStateMachine.Instance.transform;
        }

        private void Update()
        {
            if (virtualCamera.isActiveAndEnabled)
            {
                virtualConfiner.InvalidateBoundingShapeCache();
                virtualConfiner.InvalidateLensCache();
            }
        }
    }
} 