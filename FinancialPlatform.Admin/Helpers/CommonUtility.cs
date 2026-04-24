namespace FinancialPlatform.Admin.Helpers
{
    public interface ICommonUtility
    {
        string GenerateCustomId(string? prefix = "R");
        string GeneratePostFixed(double NumFactor);
        string GenerateUniqueId();
    }

    public class CommonUtility : ICommonUtility
    {
        public CommonUtility()
        {

        }

        public string GenerateCustomId(string? prefix = "R")
        {
            DateTime now = DateTime.Now;
            DateTime FrDt = new DateTime(2021, 1, 1);
            DateTime ToDt = new DateTime(now.Year, now.Month, now.Day);

            string IdPrefix = (ToDt - FrDt).TotalDays.ToString("000");

            int TotSeconds = (int)((now - ToDt).TotalSeconds * 10);
            string SecondsOfDay = TotSeconds.ToString("000000");

            //string Ts = now.ToString("fff");
            //Console.WriteLine("TS : " + Ts);

            //string FormattedTs = Ts.Replace(":", "").Replace(".", "");
            //FormattedTs = Regex.Replace(FormattedTs, @"\s", "");

            //FormattedTs = FormattedTs.Remove(FormattedTs.Length - 1, 1);

            string uid = prefix + IdPrefix + SecondsOfDay;

            return uid;
        }

        public string GenerateUniqueId()
        {
            DateTime Today = DateTime.Now;
            DateTime now = DateTime.Now;
            DateTime FrDt = new DateTime(2021, 1, 1);
            DateTime ToDt = new DateTime(now.Year, now.Month, now.Day);

            double TotDays = (ToDt - FrDt).TotalDays;
            string IdPrefix = (ToDt - FrDt).TotalDays.ToString("000");

            int TotSeconds = (int)((now - ToDt).TotalSeconds * 10);
            string SecondsOfDay = TotSeconds.ToString("000000");

            //string Ts = now.ToString("fff");
            //Console.WriteLine("TS : " + Ts);

            //string FormattedTs = Ts.Replace(":", "").Replace(".", "");
            //FormattedTs = Regex.Replace(FormattedTs, @"\s", "");

            //FormattedTs = FormattedTs.Remove(FormattedTs.Length - 1, 1);

            string uid = GeneratePostFixed(TotSeconds) + IdPrefix + SecondsOfDay;

            return uid;
        }

        public string GeneratePostFixed(double NumFactor)
        {
            double Divider26 = 26.0;
            double Divider5 = 5.0;
            double Remainder26 = (double)NumFactor % Divider26;
            Console.WriteLine("Remainder by 26 : " + Remainder26);

            double RemainderBy5 = Remainder26 % Divider5;
            Console.WriteLine("Remainder by 5 : " + RemainderBy5);

            switch (RemainderBy5)
            {
                case 1:
                    return "T";

                case 2:
                    return "X";

                case 3:
                    return "Y";

                case 4:
                    return "W";

                case 5:
                    return "R";

                case 6:
                    return "E";

                case 7:
                    return "K";

                case 8:
                    return "L";

                case 9:
                    return "U";

                case 10:
                    return "N";

                case 11:
                    return "M";

                default:
                    return "G";

            }

        }
    }
}
