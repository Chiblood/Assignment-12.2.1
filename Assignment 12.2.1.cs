/* Assignment 12.2.1.cs
(#203)Given the head of a linked list and an integer val, remove all the nodes of the linked list that has Node.val == val, and return the new head.

Example 1:
Input: head = [1,2,6,3,4,5,6], val = 6
Output: [1,2,3,4,5]

Example 2:
Input: head = [], val = 1
Output: []

Example 3:
Input: head = [7,7,7,7], val = 7
Output: []
*/
namespace Assignment_12._2._1
{
    public class Solution
    {
        public ListNode? RemoveElementsOfValueX(ListNode? head, int x)
        {
            // Create a dummy node that points to the head
            ListNode dummy = new ListNode(0);
            dummy.next = head;

            // Initialize current node to dummy
            ListNode current = dummy;

            // Traverse the linked list
            while (current.next != null)
            {
                if (current.next.val == x)
                {
                    // Skip the node with the target value
                    current.next = current.next.next;
                }
                else
                {
                    // Move to the next node
                    current = current.next;
                }
            }

            // Return the new head, which is next of dummy node
            return dummy.next;
        }
        public static void Main(string[] args)
        {
            // Example usage: remove all nodes with value 6 from the linked list
            // 1 -> 2 -> 6 -> 3 -> 4 -> 5 -> 6
            ListNode head = new ListNode(1, new ListNode(2, new ListNode(6, new ListNode(3, new ListNode(4, new ListNode(5, new ListNode(6)))))));
            int val = 6;

            Solution solution = new Solution();
            ListNode? newHead = solution.RemoveElementsOfValueX(head, val);

            // Print the modified linked list
            ListNode? current = newHead;
            while (current != null)
            {
                Console.Write(current.val + " ");
                current = current.next;
            }
            // Output should be: 1 2 3 4 5
        }
    }
}