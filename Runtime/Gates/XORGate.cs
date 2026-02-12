using UnityEngine;

namespace VAT.Logic
{
    public class XORGate : Node
    {
        [SerializeField]
        private Node[] _inputs = new Node[0];

        protected override void OnReadInputs(float deltaTime)
        {
            base.OnReadInputs(deltaTime);

            float value = 0f;

            foreach (var input in _inputs)
            {
                value = Mathf.Abs(input.Value - value);
            }

            Value = value;
        }
    }
}