using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace garment_erp2
{
    class USDEURO_N2W
    {
        public static String changeNumericToWords(double numb)
        {
            String num = numb.ToString();
            return changeToWords(num, false, "USD");
        }

        public static String changeCurrencyToWords(String numb, String typ)
        {
            return changeToWords(numb, true, typ);
        }

        public static String changeNumericToWords(String numb)
        {
            return changeToWords(numb, false, "USD");
        }

        public static String changeCurrencyToWords(double numb)
        {
            return changeToWords(numb.ToString(), true, "USD");
        }

        private static String changeToWords(String numb, bool isCurrency, String typ)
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
                        if (typ == "USD")
                        {
                            andStr = (isCurrency) ? ("dollars  and") : ("point");// just to separate whole numbers from points/cents
                            endStr = (isCurrency) ? ("cents " + endStr) : ("");
                        }
                        else if (typ == "EURO")
                        {
                            andStr = (isCurrency) ? ("euro  and") : ("point");// just to separate whole numbers from points/cents
                            endStr = (isCurrency) ? ("cent " + endStr) : ("");
                        }
                        pointStr = translateCents(points);
                    }
                }
                else if (decimalPlace <= 0)
                {
                    if (typ == "USD") { endStr = "dollars only"; }
                    else if (typ == "EURO") { endStr = "euro only"; }
                }
                val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);
            }
            catch { ;}
            return val;
        }

        private static String translateWholeNumber(String number)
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
                            pos = (numDigits % 7) + 1;
                            place = " million ";
                            break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " billion ";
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
                        if (beginsZero) word = " and " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch { ;}
            return word.Trim();
        }

        private static String tens(String digit)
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

        private static String ones(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "one";
                    break;
                case 2:
                    name = "two";
                    break;
                case 3:
                    name = "three";
                    break;
                case 4:
                    name = "four";
                    break;
                case 5:
                    name = "five";
                    break;
                case 6:
                    name = "six";
                    break;
                case 7:
                    name = "seven";
                    break;
                case 8:
                    name = "eight";
                    break;
                case 9:
                    name = "nine";
                    break;
            }
            return name;
        }

        private static String translateCents(String cents)
        {
            String cts = "", digit = "", engOne = "";
            for (int i = 0; i < cents.Length; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                {
                    engOne = "zero";
                }
                else
                {
                    engOne = ones(digit);
                }
                cts += " " + engOne;
            }
            return cts;
        }


        #region 2nd method

        //2nd method
        //---------------------------------------------------

        static string SINGLES = "one,two,three,four,five,six,seven,eight,nine";
        static string DECADES = "ten,eleven,twelve,thirteen,fourteen,fifteen,sixteen,seventeen,eighteen,nineteen";
        static string DECTYS = "twenty,thirty,forty,fifty,sixty,seventy,eighty,ninety";
        static string TIONS = ",thousand,million,billion,trillion";
        public static string Num2Words(int iNum)
        {
            int i = iNum;
            bool b = false;
            string s = "";
            if (i < 0) { b = true; i = i * -1; }
            if (i == 0)
            {
                s = "zero";
            }
            else if (i <= 2147483647)
            {
                string[] a = TIONS.Split(',');
                for (int j = 0; j <= 4; j++)
                {
                    int iii = i % 1000;
                    i = i / 1000;
                    if (iii > 0) s = nnn2words(iii) + " " + a[j] + " " + s;
                }
            }
            else
            {
                s = "out of range value";
            }
            if (b) s = "negative " + s;
            return s.Trim();
        }

        private static string nnn2words(int iNum)
        {
            string[] a = SINGLES.Split(',');
            string s = "";
            int i = iNum % 10;
            if (i > 0) s = a[i - 1];
            int ii = Convert.ToInt32(iNum % 100) / 10;
            if (ii == 1)
            {
                s = DECADES.Split(',')[i];
            }
            else if (((ii > 1) & (ii < 10)))
            {
                s = DECTYS.Split(',')[ii - 2] + " " + s;
            }
            i = (iNum / 100) % 10;
            if (i > 0) s = a[i - 1] + " hundred " + s;
            return s;
        }

        #endregion

    }
}
