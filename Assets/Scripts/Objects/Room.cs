using System;
using UnityEngine;
using Unity.Cinemachine;

namespace Objects
{
    public class CameraBounds : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D boxCollider;
        
        public float Height
        {
            set
            {
                boxCollider.size = new Vector2(boxCollider.size.x, value/16);
                transform.position -= new Vector3(0, value/32);
            }
        }
        
        public float Length
        {
            set
            {
                boxCollider.size = new Vector2(value/16, boxCollider.size.y);
                transform.position += new Vector3(value/32, 0);
            }
        }

        public float CameraSize
        {
            set => _size = value;
        }
        
        [SerializeField]
        private float _size;
        
        public GameObject virtualCameraPrefab;
        private CinemachineConfiner2D _confiner;

        private void Awake()
        {
            var go = Instantiate(virtualCameraPrefab, transform.position, Quaternion.identity);
            _confiner = go.GetComponent<CinemachineConfiner2D>();
            _confiner.BoundingShape2D = boxCollider;

            go.GetComponent<CinemachineCamera>().Lens.OrthographicSize = _size;
            _confiner.gameObject.SetActive(false);
        }


        void OnTriggerEnter2D(Collider2D other)
        {
            if(other.CompareTag("Player"))
                _confiner.gameObject.SetActive(true);
        }
        
        void OnTriggerExit2D(Collider2D other)
        {
            if(other.CompareTag("Player"))
                _confiner.gameObject.SetActive(false);
        }
    }
}