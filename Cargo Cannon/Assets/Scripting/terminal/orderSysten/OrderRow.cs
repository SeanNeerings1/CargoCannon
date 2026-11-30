using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OrderRow : MonoBehaviour
{
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text buttonText;

    public Order Order { get; private set; }

    private OrderManager manager;

    public void Setup(Order order, OrderManager owner)
    {
        Order = order;
        manager = owner;

        string[] parts = new string[order.items.Count];
        for (int i = 0; i < parts.Length; i++)
            parts[i] = order.items[i].amount + "x Box " + order.items[i].type;

        orderText.text = "Order #" + order.id + ": " + string.Join(", ", parts);
        buttonText.text = "Start Order";

        startButton.onClick.AddListener(() => manager.StartOrder(this));
    }

    public void MarkStarted()
    {
        buttonText.text = "Started";
        startButton.interactable = false;
    }
}