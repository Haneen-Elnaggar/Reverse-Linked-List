public class Solution {
    public ListNode ReverseList(ListNode head) {
        ListNode current = head;
        ListNode previous =  null;
        ListNode temp = new ListNode();

        if(current == null){
            return head;
        }        
        while(current != null){
            temp = current.next;
            current.next = previous;
            previous = current;
            current = temp;
            
        }
        return previous;

    }
}
