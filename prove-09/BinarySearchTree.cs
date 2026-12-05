using System.Collections;

namespace prove_09;

public class BinarySearchTree : IEnumerable<int> {
    private Node? _root;

    /// <summary>
    /// Insert a new node at the root of the tree.
    /// </summary>
    public void Insert(int value) {
        // Create new node
        Node newNode = new Node(value);
        // If the list is empty, then point root to the new node.
        if (_root is null)
            _root = newNode;
        // If the list is not empty, then only root will be affected.
        else
            _root.Insert(value);
    }

    /// <summary>
    /// Check to see if the tree contains a certain value
    /// </summary>
    /// <param name="value">The value to look for</param>
    /// <returns>true if found, otherwise false</returns>
    public bool Contains(int value) {
        return _root != null && _root.Contains(value);
    }

    /// <summary>
    /// Yields all values in the tree
    /// </summary>
    IEnumerator IEnumerable.GetEnumerator() {
        // call the generic version of the method
        return GetEnumerator();
    }

    /// <summary>
    /// Iterate forward through the BST
    /// </summary>
    public IEnumerator<int> GetEnumerator()
    {
        foreach (var number in TraverseForward(_root))
            yield return number;
    }

    private IEnumerable<int> TraverseForward(Node? node) {
        if (node is not null)
        {
            foreach (var x in TraverseForward(node.Left))
                yield return x;
            yield return node.Data;
            foreach (var x in TraverseForward(node.Right))
                yield return x;
        }
    }

    /// <summary>
    /// Iterate backward through the BST
    /// </summary>
    public IEnumerable<int> Reverse() {
        foreach (var number in TraverseBackward(_root))
            yield return number;
    }

    private IEnumerable<int> TraverseBackward(Node? node) {
        if (node is not null)
        {
            foreach (var x in TraverseBackward(node.Right))
                yield return x;
            yield return node.Data;
            foreach (var x in TraverseBackward(node.Left))
                yield return x;
        }
    }

    /// <summary>
    /// Get the height of the tree
    /// </summary>
    public int GetHeight() {
        if (_root is null)
            return 0;
        return _root.GetHeight();
    }

    public override string ToString() {
        return "<Bst>{" + string.Join(", ", this) + "}";
    }

    /// <summary>
    /// Given a sorted list, create a balanced BST by inserting each subrange's middle value.
    /// </summary>
    public static BinarySearchTree CreateTreeFromSortedList(int[] sortedNumbers) {
        var bst = new BinarySearchTree();
        InsertMiddle(sortedNumbers, 0, sortedNumbers.Length - 1, bst);
        return bst;
    }

    /// <summary>
    /// Recursively inserts the middle value of the current range, then each half.
    /// </summary>
    private static void InsertMiddle(int[] sortedNumbers, int first, int last, BinarySearchTree bst) {
        if (first > last)
            return;

        int middle = first + (last - first) / 2;
        bst.Insert(sortedNumbers[middle]);

        InsertMiddle(sortedNumbers, first, middle - 1, bst);
        InsertMiddle(sortedNumbers, middle + 1, last, bst);
    }
}
