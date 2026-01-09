namespace Runtime.InputInfrastructure
{
    using UnityEngine;

    public interface IInputReceiver
    {
        public void OnMove(Vector2 value);
        public void OnVerticalAxis(float value);
        public void OnHorizontalAxis(float value);
        public void OnInteract();
    }
}