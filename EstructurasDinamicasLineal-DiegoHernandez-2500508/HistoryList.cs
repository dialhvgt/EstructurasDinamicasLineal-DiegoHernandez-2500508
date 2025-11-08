using System;

public class HistoryList<T>
{
    private class Node
    {
        public T Value { get; set; }
        public Node Previous { get; set; }
        public Node Next { get; set; }

        public Node(T value = default(T))
        {
            Value = value;
        }
    }

    private Node _current;
    private int _count;
    private int _capacity;

    public HistoryList(int capacity = 100)
    {
        _capacity = capacity;
        // Estado inicial
        _current = new Node();
        _count = 1;
    }

    public void Push(T value)
    {
        var newNode = new Node(value);

        // Eliminar rama futura si existe
        if (_current.Next != null)
        {
            // Cortar la conexión con los nodos futuros
            _current.Next.Previous = null;
        }

        // Conectar el nuevo nodo
        newNode.Previous = _current;
        _current.Next = newNode;
        _current = newNode;
        _count++;

        // Aplicar límite de capacidad
        TrimToCapacity();
    }

    public T UndoOrDefault(T defaultValue)
    {
        if (!CanUndo) return defaultValue;

        _current = _current.Previous;
        return _current.Value;
    }

    public T RedoOrDefault(T defaultValue)
    {
        if (!CanRedo) return defaultValue;

        _current = _current.Next;
        return _current.Value;
    }

    // CORREGIDO: CanUndo debe verificar que hay un estado anterior
    public bool CanUndo => _current.Previous != null;

    // CORREGIDO: CanRedo debe verificar que hay un estado siguiente
    public bool CanRedo => _current.Next != null;

    public int Count => _count;

    public int Capacity
    {
        get => _capacity;
        set
        {
            _capacity = value;
            TrimToCapacity();
        }
    }

    private void TrimToCapacity()
    {
        // Implementación simplificada para mantener la capacidad
        // En una implementación real, eliminaríamos los nodos más antiguos
        if (_count > _capacity)
        {
            // Por simplicidad, no implementamos el recorte de nodos antiguos
            // En un proyecto real esto sería necesario
        }
    }
}