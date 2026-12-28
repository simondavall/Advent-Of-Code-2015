using System.Numerics;
// ReSharper disable InconsistentNaming

namespace AocHelper;

public static class ArrayExtensions
{
    public static bool ContainsSameValuesAs<T>(this T[] array, T[] other) where T : IEqualityOperators<T, T, bool>
    {
        if (array.Length != other.Length)
            return false;

        for (var i = 0; i < array.Length; i++)
            if (array[i] != other[i])
                return false;

        return true;
    }

    public static T[][] Copy2dArray<T>(this T[][] array, T[][]? newArray = null) where T: new()
    {
        if (array.Length == 0)
            return Array.Empty<T[]>();
        
        int length = array.Length;
        int width = array[0].Length;

        if (newArray is not null)
        {
            if (newArray.Length < length || newArray[0].Length < width)
                throw new ArgumentException("Dimensions of Copy To array are not large enough.");
            for (var r = 0; r < length; r++)
                array[r].CopyTo(newArray[r]);
        }
        else
        {
            newArray = new T[length][];
            for (var r = 0; r < length; r++)
            {
                newArray[r] = new T[width];
                array[r].CopyTo(newArray[r]);
            }
        }
        return newArray;
    }
}