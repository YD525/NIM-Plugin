
using System;
using System.Collections.Generic;
using NIM_Plugin.Language;

namespace NIM_Plugin.Interface.DB.Tables
{
    public class VariantMap
    {
        private Func<string, List<Dictionary<string, object>>> _ExecuteQuery = null;
        private Func<string, int> _ExecuteNonQuery = null;
        private Func<string, object> _ExecuteScalar = null;

        private string TableName = null;
        public VariantMap(Func<string, List<Dictionary<string, object>>> ExecuteQuery, Func<string, int> ExecuteNonQuery, Func<string, object> ExecuteScalar)
        {
            this._ExecuteQuery = ExecuteQuery;
            this._ExecuteNonQuery = ExecuteNonQuery;
            this._ExecuteScalar = ExecuteScalar;
        }
        public void Init(I_Language From, I_Language To)
        {
            if (From == null || To == null)
                throw new ArgumentNullException();

            if (_ExecuteQuery == null ||
                _ExecuteNonQuery == null ||
                _ExecuteScalar == null)
                throw new InvalidOperationException("Database delegates cannot be null.");

            TableName = From.LanguageName + "_" + To.LanguageName + "_VariantMap";

            string SQLOrder =
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = '" +
                TableName + "';";

            var Result = _ExecuteScalar(SQLOrder);

            if (Result == null)
            {
                SQLOrder =
                    "CREATE TABLE [" + TableName + "] (" +
                    "[VariantA] TEXT, " +
                    "[VariantB] TEXT);";

                _ExecuteNonQuery(SQLOrder);
            }
        }

        public bool SkipAny = false;
        public bool GetVariantA(string VariantA)
        {
            if (string.IsNullOrEmpty(VariantA))
                return false;

            if (SkipAny) return false;

            string SQLOrder =
                "SELECT COUNT(*) FROM [" + TableName +
                "] WHERE [VariantA] IS NOT NULL AND [VariantA] != '';";

            if (Convert.ToInt32(_ExecuteScalar(SQLOrder)) == 0)
            {
                SkipAny = true;
                return false;
            }  

            foreach (var GetChar in VariantA)
            {
                if (char.IsPunctuation(GetChar))
                    continue;

                SQLOrder =
                    "SELECT 1 FROM [" + TableName +
                    "] WHERE [VariantA] = '" + GetChar + "' LIMIT 1;";

                if (_ExecuteScalar(SQLOrder) != null)
                    return true;
            }

            return false;
        }

        public bool GetVariantB(string VariantB)
        {
            if (string.IsNullOrEmpty(VariantB))
                return false;

            if (SkipAny) return false;

            string SQLOrder =
                "SELECT COUNT(*) FROM [" + TableName +
                "] WHERE [VariantB] IS NOT NULL AND [VariantB] != '';";

            if (Convert.ToInt32(_ExecuteScalar(SQLOrder)) == 0)
            {
                SkipAny = true;
                return false;
            }

            foreach (var GetChar in VariantB)
            {
                if (char.IsPunctuation(GetChar))
                    continue;

                SQLOrder =
                    "SELECT 1 FROM [" + TableName +
                    "] WHERE [VariantB] = '" + GetChar + "' LIMIT 1;";

                if (_ExecuteScalar(SQLOrder) != null)
                    return true;
            }

            return false;
        }

        public bool Add(string VariantA, string VariantB)
        {
            if (string.IsNullOrEmpty(VariantA) || string.IsNullOrEmpty(VariantB))
                return false;

            string SQLOrder =
                "SELECT 1 FROM [" + TableName +
                "] WHERE [VariantA] = '" + VariantA +
                "' AND [VariantB] = '" + VariantB + "' LIMIT 1;";

            if (_ExecuteScalar(SQLOrder) != null)
                return true;

            SQLOrder =
                "INSERT INTO [" + TableName + "] ([VariantA], [VariantB]) VALUES ('" +
                VariantA + "','" + VariantB + "');";

            return _ExecuteNonQuery(SQLOrder) > 0;
        }
        public string ConvertVariant(string Value, string SourceColumn, string TargetColumn)
        {
            string SQLOrder =
                "SELECT [" + TargetColumn + "] FROM [" + TableName +
                "] WHERE [" + SourceColumn + "] = '" + Value + "' LIMIT 1;";

            object Result = _ExecuteScalar(SQLOrder);

            return Result == null || Result == DBNull.Value
                ? null
                : Result.ToString();
        }
    }
}
