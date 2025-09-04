var solution = new Solution();

int[] nums = { 1, 2, 3 };
var powerSet = solution.PowerSet(nums);

Console.WriteLine("Power Set:");
foreach (var subset in powerSet)
{
    Console.WriteLine("{" + string.Join(", ", subset) + "}");
}
var powerSetbit = solution.PowerSetBit(nums);

Console.WriteLine("Power Set:");
foreach (var subset in powerSet)
{
    Console.WriteLine("{" + string.Join(", ", subset) + "}");
}

public class Solution
{
    public IList<IList<int>> PowerSet(int[] nums)
    {
        var result = new List<IList<int>>();
        GenerateSubsets(nums, 0, new List<int>(), result);
        return result;
    }

    private void GenerateSubsets(int[] nums, int index, List<int> current, List<IList<int>> result)
    {
        // Add the current subset to the result
        result.Add(new List<int>(current));

        // Recursively generate subsets for remaining elements
        for (int i = index; i < nums.Length; i++)
        {
            // Include the current element
            current.Add(nums[i]);
            GenerateSubsets(nums, i + 1, current, result);
            // Backtrack by removing the element
            current.RemoveAt(current.Count - 1);
        }
    }

    public IList<IList<int>> PowerSetBit(int[] nums)
    {
        int n = nums.Length;
        IList<IList<int>> result = new List<IList<int>>();

        // Generate all possible combinations (0 to 2^n - 1)
        int totalSubsets = 1 << n; // 2^n
        for (int i = 0; i < totalSubsets; i++)
        {
            var subset = new List<int>();
            for (int j = 0; j < n; j++)
            {
                // Check if j-th bit is set
                if ((i & (1 << j)) != 0)
                {
                    subset.Add(nums[j]);
                }
            }
            result.Add(subset);
        }

        return result;
    }
}


