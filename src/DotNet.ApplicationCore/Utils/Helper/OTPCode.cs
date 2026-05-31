using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNet.ApplicationCore.Utils.Helper
{
    public class OTPCode
    {
        public static string RandomNumber(int length)
        {
            Random rnd = new Random();
            int min = (int)Math.Pow(10, length - 1);
            int max = (int)Math.Pow(10, length) - 1;
            return rnd.Next(min, max).ToString();
        }
    }
}
