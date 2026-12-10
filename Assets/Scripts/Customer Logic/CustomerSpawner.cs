using System.Collections;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [SerializeField] Customer prefab;
    [SerializeField] Transform door, counterPoint;
    [SerializeField] float interval = 10f;
    [SerializeField] Table[] tables;

    [Header("Shared UI")]
    [SerializeField] GameObject dialoguePanel;
    [SerializeField] TMPro.TMP_Text dialogueText;

    public Transform Door => door;
    Customer atCounter;
    [SerializeField] CustomerData[] normalCustomers;
    [SerializeField] CustomerData[] namedCustomers;
    IEnumerator Start()
    {
        while (true)
        {
            // only spawn if the counter spot is free, otherwise retry shortly
            if (atCounter == null) Spawn();
            else { yield return new WaitForSeconds(5f); continue; }
            yield return new WaitForSeconds(interval);
        }
    }
    CustomerData PickRandomCustomerData()
    {
        // 30% chance to spawn a named customer
        // otherwise pick a random one
        if (namedCustomers.Length > 0 && Random.value < 0.3f)
            return namedCustomers[Random.Range(0, namedCustomers.Length)];
        return normalCustomers[Random.Range(0, normalCustomers.Length)];
    }
    void Spawn()
    {
        var data = PickRandomCustomerData();
        Debug.Log("Spawning: " + data.name);
        var c = Instantiate(prefab, door.position, door.rotation);
        c.Init(this, data, dialoguePanel, dialogueText);
        atCounter = c;
        c.GoTo(counterPoint.position, c.ArrivedAtCounter);
        // c is the local variable name for the spawned customer instance
        // you can use c to access the properties and methods of the spawned customer
        // for example, you can call c.Init(...) to initialize the customer with data
        // once the method ends, c is gonna be destroyed
        // but the customer instance will still exist in the scene
        // atCounter is a reference to the spawned customer instance, so you can use it to access the customer later
    }
    public void ServeCurrent(Drink drink)
    {
        if (atCounter == null) return;
        atCounter.FinishOrder(drink);
    }
    public void LeaveCounter()
    {
        Debug.Log("Counter freed");
        atCounter = null;
    }

    public Table GetFreeTable()
    {
        foreach (var t in tables)
            if (!t.occupied) { t.occupied = true; return t; }
        return null;
    }
    public Customer GetCurrentCustomer()
    {
        return atCounter;
    }
}