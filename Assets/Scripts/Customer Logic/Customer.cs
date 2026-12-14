using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent))]
public class Customer : MonoBehaviour, IInteractable
{
    enum State { Walking, Idle, Talking, Ordering, Done }
    State state = State.Walking;
    [SerializeField] float sittingTime = 20f;
    CustomerSpawner spawner;
    NavMeshAgent agent;
    // calculate price
    private int bonus;
    private int baseReward;
    private DrinkOrder currentOrder;
    Table myTable;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    CustomerData data;
    public void Init(CustomerSpawner spawner, CustomerData data)
    {
        this.spawner = spawner;
        this.data = data;

        //var spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        //if (data.NPCSprite != null && spriteRenderer != null)
        //    spriteRenderer.sprite = data.NPCSprite;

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
        if (TimeManager.Instance != null && TimeManager.Instance.IsTransitioning) return;
        if (state == State.Ordering) { DialogueUI.Instance.Show(); return; }

        if (state != State.Idle) return;
        // if player clicks on the customer while they are ordering (basically getting stuck)
        // show the dialogue panel again
        state = State.Talking;
        StartCoroutine(OrderRoutine());
    }
    IEnumerator OrderRoutine()
    {
        DialogueUI.Instance.Show();
        foreach (string line in currentOrder.lines)
        {
            yield return DialogueUI.Instance.Type(line); // wait for typing to finish
            yield return null; // skip a frame so the opening click isn't counted
            yield return new WaitUntil(() => Mouse.current.leftButton.wasPressedThisFrame);
        }
        // after the last line, wait for a click to close the panel and show the drink options

        DialogueUI.Instance.Hide();
        state = State.Ordering;

        DrinkMakerMenu.Instance.ShowDrinkMakerMenu();
    }

    // sitting logic
    // FinishOrder needs a reference to the current customer order
    // so we pass it in from the spawner
    public void FinishOrder(Drink drink)
    {
        if (state != State.Ordering)
        {
            Debug.LogWarning($"FinishOrder ignored, state is {state}");
            return;
        }
        state = State.Done;
        DialogueUI.Instance.Hide();

        int spent = drink.GetTotalCost();
        Coin.Instance.SpendCoins(spent);

        int reward = drink.CalculateReward(currentOrder, data, bonus, baseReward);
        Coin.Instance.AddCoins(reward);
        NotifyUILogic.Instance.DisplayNotification($"Spent {spent} coins and earned {reward} coins!");

        StartCoroutine(ReactionRoutine(drink.baseMatchesOrder));
    }

    IEnumerator ReactionRoutine(bool correct)
    {
        DialogueUI.Instance.Show();
        string line = correct ? data.correctOrderDialogue : data.wrongOrderDialogue;

        yield return DialogueUI.Instance.Type(line);    // wait for typing to finish
        yield return null;                               // so the Serve click isn't counted
        yield return new WaitUntil(() => Mouse.current.leftButton.wasPressedThisFrame);

        DialogueUI.Instance.Hide();

        // check trustLevel and start a conversation
        if (correct && data.isStoryCustomer)
        {
            data.trust += 5; // increase trust level for correct order
            Debug.Log($"Customer {data.displayName} trust level increased to {data.trust}");
        }
        
        if (data.trust > 9 && data.isStoryCustomer && data.storyLevel < 3)
        {
            data.storyLevel++; // increase story level after conversation
            StoryManager.Instance.StartConversation(data.displayName.ToString() + data.storyLevel.ToString());
            data.trust = 0; // reset trust level after conversation
        }

        spawner.LeaveCounter();                          // free the counter only after they've spoken
        var table = spawner.GetFreeTable();
        if (table == null) { Leave(); yield break; }     // no seat: take it to go
        myTable = table;
        GoTo(table.seat.position, () => StartCoroutine(Sit(table)));
    }
    IEnumerator Sit(Table table)
    {
        yield return new WaitForSeconds(sittingTime);
        table.occupied = false;
        myTable = null;
        Leave();
    }
    private void Leave()
    {
        GoTo(spawner.Door.position, () => Destroy(gameObject));
    }
    void OnDestroy() => spawner?.Unregister(this);

    public void Dismiss()
    {
        StopAllCoroutines();        // kills OrderRoutine, ReactionRoutine, Walk, Sit
        if (myTable != null) { myTable.occupied = false; myTable = null; }
        Destroy(gameObject);
    }
    public void HideDrinkMakerMenu() => PopulateButtons.Instance.HidePanel();
}
