using System;
using System.Collections.Generic;
using System.Text;

namespace ExampleIKTpv25_1TAR
{
    public class ExampleFunctions
    {
        public static float Sum(float No1, float No2)
        {
            return No1 + No2;
        }

        public static string MonthName(int MonthNum)
        {
            string Month = "";
            switch (MonthNum)
            {
                case 1: Month = "January"; break;
                case 2: Month = "February"; break;
                case 3: Month = "March"; break;
                case 4: Month = "April"; break;
                case 5: Month = "May"; break;
                case 6: Month = "June"; break;
                case 7: Month = "July"; break;
                case 8: Month = "August"; break;
                case 9: Month = "September"; break;
                case 10: Month = "October"; break;
                case 11: Month = "November"; break;
                case 12: Month = "December"; break;

                default:
                    Month = "???";
                    break;
            }
            return Month;
        }
    }
}
