using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent))]
public class Customer : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject dialoguePanel;
    [SerializeField] TMPro.TMP_Text dialogueText;
    enum State { Walking, Idle, Talking, Ordering, Done }
    State state = State.Walking;
    [SerializeField] float sittingTime = 20f;
    CustomerSpawner spawner;
    NavMeshAgent agent;
    // calculate price
    private int bonus;
    private int baseReward;
    private DrinkOrder currentOrder;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    CustomerData data;
    public void Init(CustomerSpawner spawner, CustomerData data,
                 GameObject dialoguePanel, TMPro.TMP_Text dialogueText)
    {
        this.spawner = spawner;
        this.data = data;
        this.dialoguePanel = dialoguePanel;
        this.dialogueText = dialogueText;

        var spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (data.NPCSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = data.NPCSprite;

        currentOrder = data.possibleOrders[UnityEngine.Random.Range(0, data.possibleOrders.Length)];
        bonus = UnityEngine.Random.Range(data.minBonus, data.maxBonus + 1);
        baseReward = UnityEngine.Random.Range(currentOrder.minBaseReward, currentOrder.maxBaseReward + 1);
        Debug.Log($"Customer {data.displayName} initialized with bonus {bonus} and base reward {baseReward}");
    }

    // walking logic
    public void ArrivedAtCounter()
    {
        state = State.Idle;
    }
    public void GoTo(Vector3 position, Action onArrive)
    {
        StartCoroutine(Walk(position, onArrive));
    }
    IEnumerator Walk(Vector3 position, Action onArrive)
    {
        agent.SetDestination(position);
        yield return null; // wait a frame for the agent to start moving
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
            yield return null;
        onArrive?.Invoke();
    }

    // ordering logic
    public void OnClickAction()
    {
        if (state != State.Idle) return;
        // if player clicks on the customer while they are ordering (basically getting stuck)
        // show the dialogue panel again
        if (state == State.Ordering) { dialoguePanel.SetActive(true); return; }
        state = State.Talking;
        StartCoroutine(OrderRoutine());
    }
    IEnumerator OrderRoutine()
    {
        dialoguePanel.SetActive(true);
        foreach (string line in currentOrder.lines)
        {
            yield return Type(line); // wait for typing to finish
            yield return null; // skip a frame so the opening click isn't counted
            yield return new WaitUntil(() => Mouse.current.leftButton.wasPressedThisFrame);
        }
        // after the last line, wait for a click to close the panel and show the drink options
        dialoguePanel.SetActive(false);
        DrinkMakerMenu.Instance.ShowDrinkMakerMenu();
        state = State.Ordering;
    }

    // sitting logic
    // FinishOrder needs a reference to the current customer order
    // so we pass it in from the spawner
    public void FinishOrder(Drink drink)
    {
        if (state != State.Ordering) return;
        state = State.Done;
        dialoguePanel.SetActive(false);
        // spend coins
        int spent = drink.GetTotalCost();
        Coin.Instance.SpendCoins(spent);

        // calculate drink price
        int reward = drink.CalculateReward(currentOrder, data, bonus, baseReward);
        Debug.Log($"Calculated reward: {reward}");
        Coin.Instance.AddCoins(reward);
        NotifyUILogic.Instance.DisplayNotification($"Spent {spent} coins and earned {reward} coins!");

        spawner.LeaveCounter();
        var table = spawner.GetFreeTable();
        if (table == null) { Leave(); return; }          // no seat: take it to go
        GoTo(table.seat.position, () => StartCoroutine(Sit(table)));
    }
    IEnumerator Sit(Table table)
    {
        yield return new WaitForSeconds(sittingTime);
        table.occupied = false;
        Leave();
    }
    private void Leave()
    {
        GoTo(spawner.Door.position, () => Destroy(gameObject));
    }

    // make typewriter effect
    IEnumerator Type(string line)
    {
        dialogueText.text = "";
        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
    }

}
