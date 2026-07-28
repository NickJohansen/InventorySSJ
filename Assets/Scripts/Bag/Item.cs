using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] public string itemName;
    [SerializeField] public string description;
    [SerializeField] public int cost;

    [SerializeField] private bool healthPotion = false;
    [SerializeField] private bool attack = false;
    [SerializeField] private bool garbage = false;
    [SerializeField] private bool used = false;

    public string ItemName => itemName;

    // Update is called once per frame
    void Update()
    {
        
    }

    void Use()
    {
        //uses the item here!
    }
}
