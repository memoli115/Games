using UnityEngine;

public class FacesDice1:MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("midGame") || other.gameObject.CompareTag("plane"))
        {
            DieManager.Instance.DIE1 = 7 - int.Parse(gameObject.name);
        }
    }
    public void OnTriggerExit(Collider other)
    {
        DieManager.Instance.DIE1 = 0;
    }

}
