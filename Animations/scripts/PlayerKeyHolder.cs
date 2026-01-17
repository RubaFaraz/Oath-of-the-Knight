using UnityEngine;

public class PlayerKeyHolder : MonoBehaviour
{
    public bool hasKey = false;

    public void CollectKey()
    {
        hasKey = true;
        Debug.Log("Key collected!");
    }
}
