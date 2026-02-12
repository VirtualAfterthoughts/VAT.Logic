using UnityEngine;

namespace VAT.Logic
{
    public class ORGate : Node
    {
        [SerializeField]
        private Node[] _inputs = new Node[0];

        protected override void OnReadInputs(float deltaTime)
        {
            base.OnReadInputs(deltaTime);

            float maximum = 0f;
            bool hasInput = false;

            foreach (var input in _inputs)
            {
                if (!hasInput)
                {
                    maximum = input.Value;
                    hasInput = true;
                    continue;
                }

                maximum = Mathf.Max(maximum, input.Value);
            }

            Value = maximum;
        }
    }
}