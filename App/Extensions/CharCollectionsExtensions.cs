namespace Shturman.Extensions;

public static class CharCollectionsExtensions
{
    public static char[] CloneAndCast(this char[] arr)
    {
        return (char[])arr.Clone();
    }
}