using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace travelease
{
    public static class SessionManager
    {
        public static string UserID { get; set; }

        public static string UserName { get; set; }

        public static string ConnectionString { get; } =
            @"Data Source=LAPTPOOP\SQLEXPRESS;Initial Catalog=TravelEase;Integrated Security=True";
    }
}
