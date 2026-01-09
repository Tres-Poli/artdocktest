namespace Runtime.Application.Network
{
    using Unity.Netcode;
    using UnityEngine;

    public class ItemBehaviour : NetworkBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;

        private Transform _root;

        public void Hold(Transform root)
        {
            _root = root;
            _rigidbody.useGravity = false;
        }

        public void Release()
        {
            _root = null;
            _rigidbody.useGravity = true;
        }

        private void FixedUpdate()
        {
            if (IsOwner && _root)
            {
                var velocity = _root.position - transform.position;
                _rigidbody.AddForce(velocity * 50f);
            }
        }
    }
}