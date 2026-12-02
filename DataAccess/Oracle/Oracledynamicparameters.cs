using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess;


namespace IT_Hardware_Inventory_Management_System.DataAccess.Oracle
{

    public class OracleDynamicParameters : SqlMapper.IDynamicParameters
    {
        private readonly List<OracleParameter> parameters = new List<OracleParameter>();

        public void Add(string name, OracleDbType dbType, object value, ParameterDirection direction = ParameterDirection.Input)
        {
            parameters.Add(new OracleParameter(name, dbType, value, direction));
        }
        public void AddOutputParameter(string name, OracleDbType dbType)
        {
            parameters.Add(new OracleParameter(name, dbType, null, ParameterDirection.Output));
        }

        public void AddRefCursor(string name)
        {
            parameters.Add(new OracleParameter(name, OracleDbType.RefCursor, ParameterDirection.Output));
        }

        public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
        {
            var oraCmd = (OracleCommand)command;
            oraCmd.BindByName = true;

            foreach (var parameter in parameters)
            {
                oraCmd.Parameters.Add(parameter);
            }
        }

       
        public T Get<T>(string name)
        {
            var parameter = parameters.First(p => p.ParameterName == name);
            var value = parameter.Value;

            if (value == null || value is DBNull)
            {
                return default(T);
            }

            switch (value)
            {
                case global::Oracle.ManagedDataAccess.Types.OracleDecimal dec:
                    if (dec.IsNull) return default(T);
                    return (T)Convert.ChangeType(dec.Value, typeof(T));

                case global::Oracle.ManagedDataAccess.Types.OracleString str:
                    if (str.IsNull) return default(T);
                    return (T)Convert.ChangeType(str.Value, typeof(T));

                case global::Oracle.ManagedDataAccess.Types.OracleDate date:
                    if (date.IsNull) return default(T);
                    return (T)Convert.ChangeType(date.Value, typeof(T));

                default:
                    return (T)Convert.ChangeType(value, typeof(T));
            }

        }
    }
}