//using System;
//using System.Collections;
//using UnityEngine;
//using UnityEngine.AI;
//using UnityEngine.InputSystem;

//public class NamedCustomer : MonoBehaviour, IInteractable
//{
//    [SerializeField] GameObject dialoguePanel;
//    [SerializeField] TMPro.TMP_Text dialogueText;
//    [SerializeField] GameObject drinkPanel;
//    [SerializeField] string order = "Can I have a hot chocolate?";
//    enum State { Walking, Idle, Talking, Ordering, Done }
//    State state = State.Walking;
//    [SerializeField] float sittingTime = 20f;
//    CustomerSpawner spawner;
//    NavMeshAgent agent;

//    private void Awake()
//    {
//        agent = GetComponent<NavMeshAgent>();
//    }
//    public void Init(CustomerSpawner spawner, GameObject dialoguePanel, TMPro.TMP_Text dialogueText, GameObject drinkPanel)
//    {
//        this.spawner = spawner;
//        this.dialoguePanel = dialoguePanel;
//        this.dialogueText = dialogueText;
//        this.drinkPanel = drinkPanel;
//    }

//    // walking logic
//    public void ArrivedAtCounter()
//    {
//        state = State.Idle;
//    }
//    public void GoTo(Vector3 position, System.Action onArrive)
//    {
//        StartCoroutine(Walk(position, onArrive));
//    }
//    IEnumerator Walk(Vector3 position, System.Action onArrive)
//    {
//        agent.SetDestination(position);
//        yield return null; // wait a frame for the agent to start moving
//        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
//            yield return null;
//        onArrive?.Invoke();
//    }

//    // ordering logic
//    public void OnClickAction()
//    {
//        if (state != State.Idle) return;
//        state = State.Talking;
//        StartCoroutine(OrderRoutine());
//    }

//    // sitting logic
//    // FinishOrder needs a reference to the current customer order
//    // so we pass it in from the spawner
//    public void FinishOrder()
//    {
//        if (state != State.Ordering) return;
//        state = State.Done;
//        dialoguePanel.SetActive(false);
//        drinkPanel.SetActive(false);
//        Debug.Log("Order finished!");
//        spawner.LeaveCounter();

//        var table = spawner.GetFreeTable();
//        if (table == null) { Leave(); return; }          // no seat: take it to go
//        GoTo(table.seat.position, () => StartCoroutine(Sit(table)));
//    }
//    IEnumerator Sit(Table table)
//    {
//        yield return new WaitForSeconds(sittingTime);
//        table.occupied = false;
//        Leave();
//    }
//    private void Leave()
//    {
//        GoTo(spawner.Door.position, () => Destroy(gameObject));
//    }


//    // make typewriter effect
//    IEnumerator Type(string line)
//    {
//        dialogueText.text = "";
//        foreach (char c in line)
//        {
//            dialogueText.text += c;
//            yield return new WaitForSeconds(0.03f);
//        }
//    }
//    IEnumerator OrderRoutine()
//    {
//        dialoguePanel.SetActive(true);
//        yield return Type(order);          // wait for typing to finish
//        yield return null;                 // skip a frame so the opening click isn't counted
//        yield return new WaitUntil(() => Mouse.current.leftButton.wasPressedThisFrame);
//        drinkPanel.SetActive(true);
//        state = State.Ordering;
//    }
//}
