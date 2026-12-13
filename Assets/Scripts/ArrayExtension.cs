public static class ArrayExtension
{
    public static Queue<T> ToQueue<T>(this T[] start)
    {
        Queue<T> result = new();
        foreach (var t in start)
        {
            result.Enqueue(t);
        }
        return result;
    }
}