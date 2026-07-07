using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Web;
using System.Linq;

/// <summary>
/// Summary description for AdduniversityBAL
/// </summary>
public class RS_N2W1
{

    public RS_N2W1()
    {
        //
    }

    public String changeNumericToWords(double numb)
    {

        String num = numb.ToString();

        return changeToWords(num, false);

    }

    public String changeCurrencyToWords(String numb)
    {

        return changeToWords(numb, true);

    }

    public String changeNumericToWords(String numb)
    {

        return changeToWords(numb, false);

    }

    public String changeCurrencyToWords(double numb)
    {

        return changeToWords1(numb.ToString(), true);

    }
    public String changeCurrencyToWords_pound(double numb)
    {

        return changeToWords_pound(numb.ToString(), true);

    }
    public String changeCurrencyToWords_INR(double numb)
    {

        return changeToWords_currency_inr(numb.ToString(), true);

    }

    public String changeCurrencyToWords_USD(double numb)
    {

        return changeToWords_currency_usd(numb.ToString(), true);

    }

    private String changeToWords_pound(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

        String endStr = (isCurrency) ? ("only") : ("");

        try
        {

            int decimalPlace = numb.IndexOf(".");

            if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);

                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? ("POUND "  + " AND ") : (" point ");// just to separate whole numbers from points/cents

                    endStr = (isCurrency) ? (" PENCE " + endStr) : ("");

                    //pointStr = translateCents(points);
                    pointStr = translateWholeNumber(points);

                }

            }

            else if (decimalPlace <= 0) { endStr = " "; }

            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim() , andStr, pointStr, endStr);

        }

        catch { ;}

        return val;

    }
    
    private String changeToWords(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

        String endStr = (isCurrency) ? (" only") : ("");

        try
        {

            int decimalPlace = numb.IndexOf(".");

            if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);

                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? ("dirhams " + " AND ") : (" point ");// just to separate whole numbers from points/cents

                    endStr = (isCurrency) ? (" fils " + endStr) : ("");

                    //pointStr = translateCents(points);
                    pointStr = translateWholeNumber(points);

                }

            }

            else if (decimalPlace <= 0) { endStr = " "; }

            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

        }

        catch { ;}

        return val;

    }

    private String changeToWords1(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

        String endStr = (isCurrency) ? ("only") : ("");

        try
        {

            int decimalPlace = numb.IndexOf(".");

            if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);

                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? (" DIRHAMS AND ") : (" point ");// just to separate whole numbers from points/cents

                    endStr = (isCurrency) ? ("FILES " + endStr) : ("");

                    //pointStr = translateCents(points);
                    pointStr = translateWholeNumber(points);

                }

            }

            else if (decimalPlace <= 0) { endStr = "DIRHAMS ONLY "; }

            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

        }

        catch { ;}

        return val;

    }
    private String changeToWords_currency_usd(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

        String endStr = (isCurrency) ? ("only") : ("");

        try
        {

            int decimalPlace = numb.IndexOf(".");

            if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);

                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? ("Doller " + "AND") : (" point ");// just to separate whole numbers from points/cents

                    endStr = (isCurrency) ? (" Cents " + endStr) : ("");

                    //pointStr = translateCents(points);
                    pointStr = translateWholeNumber(points);

                }

            }

            else if (decimalPlace <= 0) { endStr = " "; }

            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

        }

        catch { ;}

        return val;

    }

    private String changeToWords_currency_inr(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

        String endStr = (isCurrency) ? ("only") : ("");

        try
        {

            int decimalPlace = numb.IndexOf(".");

            if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);

                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? (" Ruppes " + " AND ") : (" point ");// just to separate whole numbers from points/cents

                    endStr = (isCurrency) ? (" Paisa " + endStr) : ("");

                    //pointStr = translateCents(points);
                    pointStr = translateWholeNumber(points);

                }

            }

            else if (decimalPlace <= 0) { endStr = " "; }

            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

        }

        catch {; }

        return val;

    }

    private String changeToWords_currency_gbp(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

        String endStr = (isCurrency) ? ("only") : ("");

        try
        {

            int decimalPlace = numb.IndexOf(".");

            if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);

                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? ("POUND " + " AND ") : (" point ");// just to separate whole numbers from points/cents

                    endStr = (isCurrency) ? (" PENS " + endStr) : ("");

                    //pointStr = translateCents(points);
                    pointStr = translateWholeNumber(points);

                }

            }

            else if (decimalPlace <= 0) { endStr = " "; }

            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

        }

        catch { ;}

        return val;

    }
    private String translateWholeNumber(String number)
    {

        string word = "";

        try
        {

            bool beginsZero = false;//tests for 0XX

            bool isDone = false;//test if already translated

            double dblAmt = (Convert.ToDouble(number));

            //if ((dblAmt > 0) && number.StartsWith("0"))

            if (dblAmt > 0)
            {//test for zero or digit zero in a nuemric

                beginsZero = number.StartsWith("0");

                int numDigits = number.Length;

                int pos = 0;//store digit grouping

                String place = "";//digit grouping name:hundres,thousand,etc...

                switch (numDigits)
                {

                    case 1://ones' range

                        word = ones(number);

                        isDone = true;

                        break;

                    case 2://tens' range

                        word = tens(number);

                        isDone = true;

                        break;

                    case 3://hundreds' range

                        pos = (numDigits % 3) + 1;

                        place = " hundred ";

                        break;

                    case 4://thousands' range

                    case 5:

                    case 6:

                        pos = (numDigits % 4) + 1;

                        place = " thousand ";

                        break;

                    case 7://millions' range

                    case 8:

                    case 9:

                        pos = (numDigits % 6) + 1;

                        place = " lac ";

                        break;

                    case 10://Billions's range

                        pos = (numDigits % 8) + 1;

                        place = " crore ";

                        break;

                    //add extra case options for anything above Billion...

                    default:

                        isDone = true;

                        break;

                }

                if (!isDone)
                {//if transalation is not done, continue...(Recursion comes in now!!)

                    word = translateWholeNumber(number.Substring(0, pos)) + place + translateWholeNumber(number.Substring(pos));
                    
                    //check for trailing zeros

                    //if (beginsZero) word = " and " + word.Trim();

                }

                //ignore digit grouping names
                if (word.Trim().Equals(place.Trim())) word = "";

            }

        }

        catch { ;}
        return word.Trim();

    }

    private String tens(String digit)
    {

        int digt = Convert.ToInt32(digit);

        String name = null;

        switch (digt)
        {

            case 10:

                name = "ten";

                break;

            case 11:

                name = "eleven";

                break;

            case 12:

                name = "twelve";

                break;

            case 13:

                name = "thirteen";

                break;

            case 14:

                name = "fourteen";

                break;

            case 15:

                name = "fifteen";

                break;

            case 16:

                name = "sixteen";

                break;

            case 17:

                name = "seventeen";

                break;

            case 18:

                name = "eighteen";

                break;

            case 19:

                name = "nineteen";

                break;

            case 20:

                name = "twenty";

                break;

            case 30:

                name = "thirty";

                break;

            case 40:

                name = "fourty";

                break;

            case 50:

                name = "fifty";

                break;

            case 60:

                name = "sixty";

                break;

            case 70:

                name = "seventy";

                break;

            case 80:

                name = "eighty";

                break;

            case 90:

                name = "ninety";

                break;

            default:

                if (digt > 0)
                {

                    name = tens(digit.Substring(0, 1) + "0") + " " + ones(digit.Substring(1));

                }

                break;

        }

        return name;

    }

    private String ones(String digit)
    {

        int digt = Convert.ToInt32(digit);

        String name = "";

        switch (digt)
        {

            case 1:

                name = "ONE";

                break;

            case 2:

                name = "TWO";

                break;

            case 3:

                name = "THREE";

                break;

            case 4:

                name = "FOUR";

                break;

            case 5:

                name = "FIVE";

                break;

            case 6:

                name = "SIX";

                break;

            case 7:

                name = "SEVEN";

                break;

            case 8:

                name = "EIGHT";

                break;

            case 9:

                name = "NINE";

                break;

        }

        return name;

    }

    private String translateCents(String cents)
    {
        String cts = "", digit = "", engOne = "";

        for (int i = 0; i < cents.Length; i++)
        {

            digit = cents[i].ToString();

            if (digit.Equals("0"))
            {

                engOne = "Zero";

            }

            else
            {

                engOne = ones(digit);

            }

            cts += " " + engOne;

        }

        return cts;

    }


}
