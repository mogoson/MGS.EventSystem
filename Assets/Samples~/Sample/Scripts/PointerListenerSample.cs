/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  PointerListenerSample.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  12/10/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using UnityEngine;
using UnityEngine.EventSystems;

namespace MGS.EventSystem.Sample
{
    [RequireComponent(typeof(PointerListener))]
    public class PointerListenerSample : MonoBehaviour
    {
        private void Awake()
        {
            var listener = GetComponent<PointerListener>();
            listener.OnPointerEnterEvent += OnPointerEnter;
            listener.OnPointerMoveEvent += OnPointerMove;
            listener.OnPointerExitEvent += OnPointerExit;
            listener.OnPointerDownEvent += OnPointerDown;
            listener.OnPointerUpEvent += OnPointerUp;
            listener.OnPointerClickEvent += OnPointerClick;
        }

        private void OnPointerEnter(PointerEventData eventData)
        {
            Debug.Log($"OnPointerEnter {name}");
        }

        private void OnPointerMove(PointerEventData eventData)
        {
            Debug.Log($"OnPointerMove {name}");
        }

        private void OnPointerExit(PointerEventData eventData)
        {
            Debug.Log($"OnPointerExit {name}");
        }

        private void OnPointerDown(PointerEventData eventData)
        {
            Debug.Log($"OnPointerDown {name}");
        }

        private void OnPointerUp(PointerEventData eventData)
        {
            Debug.Log($"OnPointerUp {name}");
        }

        private void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log($"OnPointerClick {eventData.clickCount} {name}");
        }

        private void OnDestroy()
        {
            var listener = GetComponent<PointerListener>();
            listener.OnPointerEnterEvent -= OnPointerEnter;
            listener.OnPointerMoveEvent -= OnPointerMove;
            listener.OnPointerExitEvent -= OnPointerExit;
            listener.OnPointerDownEvent -= OnPointerDown;
            listener.OnPointerUpEvent -= OnPointerUp;
            listener.OnPointerClickEvent -= OnPointerClick;
        }
    }
}