using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [SerializeField] private Transform listParent;
    [SerializeField] private OrderRow rowPrefab;
    [SerializeField] private int startingOrders = 4;

    public event System.Action<Order> OnOrderStarted;

    private int nextId = 1;
    private readonly List<OrderRow> rows = new List<OrderRow>();

    private void Start()
    {
        for (int i = 0; i < startingOrders; i++)
            AddOrder(GenerateOrder());
    }

    public Order GenerateOrder()
    {
        Order order = new Order { id = nextId++ };

        int kinds = Random.Range(1, 3);
        int total = System.Enum.GetValues(typeof(BoxType)).Length;

        while (order.items.Count < kinds)
        {
            BoxType type = (BoxType)Random.Range(0, total);

            bool alreadyInOrder = order.items.Exists(x => x.type == type);
            if (alreadyInOrder) continue;

            order.items.Add(new BoxRequirement { type = type, amount = Random.Range(1, 6) });
        }

        return order;
    }

    public void AddOrder(Order order)
    {
        OrderRow row = Instantiate(rowPrefab, listParent);
        row.Setup(order, this);
        rows.Add(row);
    }

    public void StartOrder(OrderRow row)
    {
        Order order = row.Order;
        if (order.started) return;

        order.started = true;
        row.MarkStarted();
        OnOrderStarted?.Invoke(order);
    }
}