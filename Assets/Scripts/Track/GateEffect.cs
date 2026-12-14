using System;
using UnityEngine;

namespace CrowdGates.Track
{
    public enum GateOperation
    {
        Add,
        Subtract,
        Multiply
    }

    [Serializable]
    public struct GateEffect
    {
        public GateOperation operation;
        [Min(1)] public int value;

        public GateEffect(GateOperation operation, int value)
        {
            this.operation = operation;
            this.value = value;
        }

        public bool IsHelpful => operation != GateOperation.Subtract;

        public string Label
        {
            get
            {
                switch (operation)
                {
                    case GateOperation.Add: return "+" + value;
                    case GateOperation.Subtract: return "-" + value;
                    default: return "X" + value;
                }
            }
        }

        public int ApplyTo(int count)
        {
            switch (operation)
            {
                case GateOperation.Add: return count + value;
                case GateOperation.Subtract: return Mathf.Max(0, count - value);
                default: return count * value;
            }
        }
    }
}
