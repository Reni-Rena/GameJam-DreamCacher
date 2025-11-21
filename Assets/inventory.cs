using UnityEngine;
using UnityEngine.UI;

public class inventory : MonoBehaviour
{
    public int spiritCount;
    public Text spiritCountText;

    public static inventory instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("il n'y a plus d'une instance de Inventory dans la scène");
            return;
        }

        instance = this;
    }

    public void AddSpirit(int count)
    {
        spiritCount += count;
        spiritCountText.text = spiritCount.ToString();
    }
}
