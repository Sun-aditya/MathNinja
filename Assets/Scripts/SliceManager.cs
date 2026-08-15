using UnityEngine;

public class SliceManager : MonoBehaviour
{
    private Vector3 lastPos;
    private bool isSwiping = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isSwiping = true;
            lastPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isSwiping = false;
        }
        else if (Input.GetMouseButton(0) && isSwiping)
        {
            Vector3 currentPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D hit = Physics2D.Linecast(lastPos, currentPos);
            if (hit.collider != null)
            {
                FallingNumber fn = hit.collider.GetComponent<FallingNumber>();
                if (fn != null)
                {
                    fn.Slice();
                }
            }

            lastPos = currentPos;
        }
    }
}