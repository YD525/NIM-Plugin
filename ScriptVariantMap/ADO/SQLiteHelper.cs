using NIM_Plugin.Core;
using NIM_Plugin.DB;
using NIM_Plugin.Interface.DB.Tables;
using ScriptVariantMap.Maps;

namespace ScriptVariantMap.ADO
{
    public class SQLiteHelper : I_Database
    {
        public static SQLiteHelper Instance = new SQLiteHelper();

        public DB_ExecuteQuery ExecuteQuery;
        public DB_ExecuteNonQuery ExecuteNonQuery;
        public DB_ExecuteScalar ExecuteScalar;

        private bool CanUse = false;
        public bool Bind(DB_ExecuteQuery ExecuteQuery, DB_ExecuteNonQuery ExecuteNonQuery, DB_ExecuteScalar ExecuteScalar)
        {
            this.ExecuteQuery = ExecuteQuery;
            this.ExecuteNonQuery = ExecuteNonQuery;
            this.ExecuteScalar = ExecuteScalar;

            if (this.ExecuteQuery != null && this.ExecuteNonQuery != null && this.ExecuteScalar != null)
            {
                return true;
            }

            return false;
        }
        public void OnBound()
        {
            CanUse = true;

            Init();
        }

        public void Init()
        {
            if (CanUse)
            {
                ZHVariantMap.Init();
            }
        }
       
    }
}
