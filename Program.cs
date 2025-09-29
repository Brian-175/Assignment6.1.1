class Program
{
    static void Main(string[] args)
    {
        LinkedList<House> houseList = new LinkedList<House>();

        houseList.Add(new House(101, "123 Cary St", "Ranch"));
        houseList.Add(new House(102, "456 Broad St", "Colonial"));
        houseList.Add(new House(103, "789 Main St", "Townhouse"));

        houseList.Display();
    }
}

public class Node<T>
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }

    public Node(T data)
    {
        Data = data;
        Next = null;
    }
}

public class LinkedList<T>
{
    private Node<T> head;


    public void Add(T data)
    {
        Node<T> newNode = new Node<T>(data);

        if (head == null)
        {
            head = newNode;
        }
        else
        {
            Node<T> temp = head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
        }
    }

    public void Display()
    {
        if (head == null)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        Node<T> temp = head;
        while (temp != null)
        {
            Console.WriteLine(temp.Data);
            temp = temp.Next;
        }
    }
}

    public class House
{
    public int HouseNumber { get; set; }
    public string Address {  get; set; }
    public string HouseType { get; set; }
    
    public House(int houseNumber, string address, string houseType)
    {
        HouseNumber = houseNumber;
        Address = address;
        HouseType = houseType;
        
    }

    public override string ToString()
    {
        return $"House Number: {HouseNumber}, Address: {Address}, Type: {HouseType}";
    }
}

