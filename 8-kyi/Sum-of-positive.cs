// https://www.codewars.com/kata/5715eaedb436cf5606000381/train/csharp

using System;

public class Kata
{
  public static int PositiveSum(int[] arr)
  {
    int sum = 0;

    foreach(int n in arr)
    {
      if (n > 0)
      {
        sum += n;
      }
    }
    
    return sum;
  }
}
