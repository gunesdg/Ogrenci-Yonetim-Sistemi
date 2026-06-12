using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormOgrenciKayit.Crud
{
    public class Baglanti
    {
        public static  SqlConnection GetConnection()
        {
            return new SqlConnection("Server = .\\SQLEXPRESS ; Database = ogrenci_DB ; Trusted_Connection = True");
        }
    }
}
// server ve veritabanı adı girilir (bunların dışında kullanıcı adı ve şifre de girlir ancak biz kullanıcı adı kullanmadık)