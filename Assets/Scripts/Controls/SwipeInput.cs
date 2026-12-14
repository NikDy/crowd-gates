using System;
using UnityEngine;

namespace CrowdGates.Controls
{
    public sealed class SwipeInput : MonoBehaviour
    {
        private Vector3 lastPointer;
        private bool isHeld;
        private bool wasTouched;

        public event Action FirstTouch;

        public float HorizontalDelta { get; private set; }

        private void Update()
        {
            HorizontalDelta = 0f;

            if (Input.GetMouseButtonDown(0))
                Press();
            else if (isHeld && Input.GetMouseButton(0))
                Drag();

            if (Input.GetMouseButtonUp(0))
                isHeld = false;
        }

        private void Press()
        {
            isHeld = true;
            lastPointer = Input.mousePosition;

            if (wasTouched)
                return;

            wasTouched = true;
            FirstTouch?.Invoke();
        }

        private void Drag()
        {
            var pointer = Input.mousePosition;
            HorizontalDelta = (pointer.x - lastPointer.x) / Screen.width;
            lastPointer = pointer;
        }
    }
}
