using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.BST
{
    public class BSTNode<TKey, TValue> where TKey : IComparable<TKey>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public BSTNode<TKey, TValue> Left { get; set; }
        public BSTNode<TKey, TValue> Right { get; set; }

        public BSTNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
}