using Microsoft.AspNetCore.Mvc;

namespace RestWithASPNET10.Utils;

public static class NumberHelper
{
  public static bool IsNumeric(string strNumber)
  {
    decimal decimalValue;
    bool isNumber = decimal.TryParse(
      strNumber,
      System.Globalization.NumberStyles.Any,
      System.Globalization.NumberFormatInfo.InvariantInfo,
      out decimalValue
    );
    return isNumber;
  }

  public static decimal ConvertToDecimal(string strNumber)
  {
    decimal decimalValue;
    if (decimal.TryParse(
      strNumber,
      System.Globalization.NumberStyles.Any,
      System.Globalization.NumberFormatInfo.InvariantInfo,
      out decimalValue)
    )
    {
      return decimalValue;
    }
    return 0;
  }
}