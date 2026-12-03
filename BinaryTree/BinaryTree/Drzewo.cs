#nullable disable

namespace BinaryTree
{
    // 1. Struktura pojedynczego węzła
    public class Node
    {
        public int Value;
        public Node Left;
        public Node Right;

        public Node(int val)
        {
            Value = val;
            Left = null;
            Right = null;
        }
    }

    // 2. Cała logika drzewa BST
    public class BST
    {
        public Node Root;

        // --- DODAWANIE ---
        public void Insert(int val)
        {
            Root = InsertRec(Root, val);
        }

        private Node InsertRec(Node current, int val)
        {
            if (current == null)
            {
                return new Node(val);
            }

            if (val < current.Value)
            {
                current.Left = InsertRec(current.Left, val);
            }
            else if (val > current.Value)
            {
                current.Right = InsertRec(current.Right, val);
            }

            return current;
        }

        // --- USUWANIE ---
        public void Delete(int val)
        {
            Root = DeleteRec(Root, val);
        }

        private Node DeleteRec(Node current, int val)
        {
            if (current == null) return null;

            if (val < current.Value)
            {
                current.Left = DeleteRec(current.Left, val);
            }
            else if (val > current.Value)
            {
                current.Right = DeleteRec(current.Right, val);
            }
            else
            {
                // Przypadek 1 i 2: Brak dzieci lub tylko jedno dziecko
                if (current.Left == null) return current.Right;
                if (current.Right == null) return current.Left;

                // Przypadek 3: Dwoje dzieci -> szukamy najmniejszej wartości w prawym poddrzewie
                current.Value = MinValue(current.Right);
                current.Right = DeleteRec(current.Right, current.Value);
            }
            return current;
        }

        private int MinValue(Node node)
        {
            int min = node.Value;
            while (node.Left != null)
            {
                min = node.Left.Value;
                node = node.Left;
            }
            return min;
        }
    }
}