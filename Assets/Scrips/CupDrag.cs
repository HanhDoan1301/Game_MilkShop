//using UnityEngine;

//public class CupDrag : MonoBehaviour
//{
//    public bool isDragging = false;

//    void Start()
//    {
//        isDragging = false;
//    }

//    void OnMouseDown()
//    {
//        isDragging = true;
//    }

//    void OnMouseUp()
//    {
//        StopDragging();
//    }

//    void Update()
//    {
//        if (isDragging)
//        {
//            Vector3 mousePos =
//                Camera.main.ScreenToWorldPoint(Input.mousePosition);

//            mousePos.z = 0;

//            transform.position = mousePos;
//        }
//    }

//    // Hàm dừng kéo
//    public void StopDragging()
//    {
//        isDragging = false;
//    }
//}