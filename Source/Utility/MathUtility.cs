using UnityEngine;

namespace Mastery.Core.Utility
{
    public static class MathUtility
    {
        public static float RoundUp(float value, int decimalPoint)
        {
            float scale = Mathf.Pow(10, decimalPoint);

            return Mathf.Ceil(value * scale) / scale;
        }

        public static int OperateInt(int value, int operation, OperationType type)
        {
            if (type == OperationType.Additive)
            {
                value += operation;
            }
            else if (type == OperationType.Subtractive)
            {
                value -= operation;
            }
            else if (type == OperationType.Multiplicative)
            {
                value *= operation;
            }
            else if (type == OperationType.Divisive)
            {
                value /= operation;
            }
            else if (type == OperationType.Equative)
            {
                value = operation;
            }

            return value;
        }

        public static float OperateFloat(float value, float operation, OperationType type)
        {
            if (type == OperationType.Additive)
            {
                value += operation;
            }
            else if (type == OperationType.Subtractive)
            {
                value -= operation;
            }
            else if (type == OperationType.Multiplicative)
            {
                value *= operation;
            }
            else if (type == OperationType.Divisive)
            {
                value /= operation;
            }
            else if (type == OperationType.Equative)
            {
                value = operation;
            }

            return value;
        }
    }

    public enum OperationType { Additive = 0, Subtractive = 1, Multiplicative = 2, Divisive = 3, Equative = 4 }
}