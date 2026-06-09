using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OIH
{
    public class SQLConnect
    {
        public string database = "masterpool";
        public string server = "localhost";
        public string userid = "root";
        public string password = "vertrigo";
        public string GetConnect()
        {
            return $"database={database};server={server};userid={userid};password={password}";
        }
    }
}
