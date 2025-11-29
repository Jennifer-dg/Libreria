using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.BST
{
    public class BinarySearchTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        public BSTNode<TKey, TValue> Root { get; private set; }

        public void Insert(TKey key, TValue value)
        {
            Root = InsertNode(Root, key, value);
        }

        private BSTNode<TKey, TValue> InsertNode(BSTNode<TKey, TValue> node, TKey key, TValue value)
        {
            if (node == null)
                return new BSTNode<TKey, TValue>(key, value);

            int cmp = key.CompareTo(node.Key);

            if (cmp < 0)
                node.Left = InsertNode(node.Left, key, value);
            else if (cmp > 0)
                node.Right = InsertNode(node.Right, key, value);
            else
                node.Value = value; 

            return node;
        }

        public void Delete(TKey key)
        {
            Root = DeleteNode(Root, key);
        }

        private BSTNode<TKey, TValue> DeleteNode(BSTNode<TKey, TValue> node, TKey key)
        {
            if (node == null)
                return null;

            int cmp = key.CompareTo(node.Key);

            if (cmp < 0)
                node.Left = DeleteNode(node.Left, key);
            else if (cmp > 0)
                node.Right = DeleteNode(node.Right, key);
            else
            {
                if (node.Left == null && node.Right == null)
                    return null;

                if (node.Left == null)
                    return node.Right;
                if (node.Right == null)
                    return node.Left;

                var successor = FindMin(node.Right);
                node.Key = successor.Key;
                node.Value = successor.Value;
                node.Right = DeleteNode(node.Right, successor.Key);
            }

            return node;
        }

        private BSTNode<TKey, TValue> FindMin(BSTNode<TKey, TValue> node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        public IEnumerable<KeyValuePair<TKey, TValue>> InOrder()
        {
            return InOrderTraversal(Root);
        }

        private IEnumerable<KeyValuePair<TKey, TValue>> InOrderTraversal(BSTNode<TKey, TValue> node)
        {
            if (node != null)
            {
                foreach (var n in InOrderTraversal(node.Left))
                    yield return n;

                yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value);

                foreach (var n in InOrderTraversal(node.Right))
                    yield return n;
            }
        }
    }
}
