using System;

namespace ED262C
{
    public class AVL<T> : BST<T> where T: IComparable
    {
        protected override TreeNode<T> InsertRecursive(TreeNode<T> current, T value)
        {
            //return RebalanceNode(base.InsertRecursive(current, value));
            // Insertamos normalmente segun BST
            current = base.InsertRecursive(current, value);
            // Balanceamos nodo que quedo insertado
            current = RebalanceNode(current);
            // Devolvemos el nodo post-balance
            return current;
        }
        protected override TreeNode<T> RemoveRecursive(TreeNode<T> current, T value)
        {
            return RebalanceNode(base.RemoveRecursive(current, value));
        }
        protected virtual TreeNode<T> RebalanceNode(TreeNode<T> node)
        {
            if (node == null)
            {
                return null;
            }
            int bf = GetNodeBalanceFactor(node);
            // Caso Lx
            if(bf > 1)
            {
                // Caso LL
                if (GetNodeBalanceFactor(node.Left) >= 0)
                {
                    return RotateRight(node);
                }
                // Caso LR
                else
                {
                    return RotateLeftRight(node);
                }
            }
            // Caso Rx
            else if(bf < -1)
            {
                // Caso RR
                if (GetNodeBalanceFactor(node.Right) <= 0)
                {
                    return RotateLeft(node);
                }
                // Caso RL
                else
                {
                    return RotateRightLeft(node);
                }
            }
            return node;
        }
        TreeNode<T> RotateLeftRight(TreeNode<T> node)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }
        TreeNode<T> RotateRightLeft(TreeNode<T> node)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }
        TreeNode<T> RotateLeft(TreeNode<T> x)
        {
            TreeNode<T> y = x.Right;
            TreeNode<T> t2 = y.Left;

            y.Left = x;
            x.Right = t2;

            return y;
        }

        TreeNode<T> RotateRight(TreeNode<T> y)
        {
            TreeNode<T> x = y.Left;
            TreeNode<T> t2 = x.Right;

            x.Right = y;
            y.Left = t2;

            return x;
        }
    }
    
}