using System;

namespace ExtentionFilter;

public static class ExtensionsFilter
{
    public static int[] Filter(this int[] array, Func<int, bool> predicate)
    {
        if (array == null)
            throw new ArgumentNullException("array");
        if (predicate == null)
            throw new ArgumentNullException("predicate");

        int count = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (predicate(array[i]))
            {
                count++;
            }
        }

        int[] result = new int[count];
        int j = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (predicate(array[i]))
            {
                result[j] = array[i];
                j++;
            }
        }
        return result;
    }
}

