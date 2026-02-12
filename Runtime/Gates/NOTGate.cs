using UnityEngine;

namespace VAT.Logic
{
    public class NOTGate : Node
    {
        [SerializeField]
        private Node _input = null;

        protected override void OnReadInputs(float deltaTime)
        {
            base.OnReadInputs(deltaTime);

            if (_input == null)
            {
                return;
            }

            Value = Mathf.Clamp01(1f - _input.Value);
        }
    }
}