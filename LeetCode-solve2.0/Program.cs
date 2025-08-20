using System.ComponentModel.DataAnnotations;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();

        #region Leed code Problem no : 2, Level : Mid
        ////List 1
        //ListNode l1 = new ListNode(2);
        //l1.next = new ListNode(4);
        //l1.next.next = new ListNode(3);

        ////List 2
        //ListNode l2 = new ListNode(5);
        //l2.next = new ListNode(6);
        //l2.next.next = new ListNode(4);



        //ListNode result = solution.AddTwoNumbers(l1, l2);

        //List<int> nums = new List<int>();

        ////print the result list
        //while(result !=null)
        //{
        //    nums.Add(result.val);
        //    result = result.next;
        //}

        //Console.WriteLine("["+String.Join(",", nums)+"]");

        #endregion


        //Console.WriteLine(solution.LengthOfLongestSubstring("abcabcbb")); ok
        //Console.WriteLine(solution.LengthOfLongestSubstring("bbbbb")); ok
        Console.WriteLine(solution.LengthOfLongestSubstring("pwwkew"));
        //Console.WriteLine(solution.LengthOfLongestSubstring(" "));
        //Console.WriteLine(solution.LengthOfLongestSubstring("dvdf"));


    }
}

public class ListNode
{
    public int val;
    public ListNode next;

    public ListNode(int x)
    {
        val = x;
    }
}

public class Solution
{
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        ListNode dummyhead = new ListNode(0);
        ListNode current = dummyhead;

        int carry = 0;

        while(l1 != null || l2 != null || carry !=0)
        {
            int sum = carry;

            if (l1 != null)
            {
                sum += l1.val;
                l1 = l1.next;
            }

            if (l2 != null)
            {
                sum += l2.val;
                l2 = l2.next;
            }

            carry = sum / 10;
            int currentDigit = sum % 10;

            current.next = new ListNode(currentDigit);
            current = current.next;

        }

        return dummyhead.next;
    }

    public int LengthOfLongestSubstring(string s)
    {
        var seen = new Dictionary<char, int>();
        int left = 0, maxLen = 0;

        // abc abc bb

        for (int right = 0; right< s.Length; right++)
        {
            var tmp0 = s[right];
            var tmp1 = seen.ContainsKey(s[right]); 
           

            if (seen.ContainsKey(s[right]) && seen[s[right]] >= left)
            {
                var tmp2 = seen[s[right]];
                // move left pointer just after the last duplicate

                left = seen[s[right]] + 1;
             
            }

            seen[s[right]] = right;
            maxLen = Math.Max(maxLen,  right - left+1);


        }


        return maxLen;
    }
}
