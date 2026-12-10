/*************************************************************************
 *  Copyright © 2026 Mogoson All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  DragListener.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  12/10/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System;
using UnityEngine.EventSystems;

namespace MGS.EventSystem
{
    public class DragListener : EventListener,
    IInitializePotentialDragHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action<PointerEventData> OnInitializeDragEvent;
        public event Action<PointerEventData> OnBeginDragEvent;
        public event Action<PointerEventData> OnDragEvent;
        public event Action<PointerEventData> OnEndDragEvent;

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            OnInitializeDragEvent?.Invoke(eventData);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            OnBeginDragEvent?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            OnDragEvent?.Invoke(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            OnEndDragEvent?.Invoke(eventData);
        }

        public override void Clear()
        {
            OnInitializeDragEvent = null;
            OnBeginDragEvent = null;
            OnDragEvent = null;
            OnEndDragEvent = null;
        }
    }
}