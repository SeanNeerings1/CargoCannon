using System.Collections.Generic;

public enum BoxType { A, B, C, D, E, F }

[System.Serializable]
public class BoxRequirement
{
    public BoxType type;
    public int amount;
}

public class Order
{
    public int id;
    public List<BoxRequirement> items = new List<BoxRequirement>();
    public bool started;
}