using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ASSEMBLY_MGMT.Utility
{
    public class Database
    {
        private SqlConnectionStringBuilder connectionStringBuilder;
        private SqlConnection _connection;
        public SqlConnection Connection { get { return _connection; } }

        public enum SourceREDBOW
        {
            REDBOW
        }

        public enum CatalogREDBOW
        {
            Thailis,
            ThailisArc
        }

        public enum SourceGREENBOW
        {
            GREENBOW
        }

        public enum CatalogGREENBOW
        {
            ThaiKB
        }

        public Database (SourceREDBOW source, CatalogREDBOW catalog)
        {
            connectionStringBuilder = new SqlConnectionStringBuilder();
            connectionStringBuilder.Clear();
            switch (source)
            {
                case SourceREDBOW.REDBOW:
                    {
                        connectionStringBuilder.DataSource = "redbow";
                        connectionStringBuilder.UserID = "thrftest";
                        connectionStringBuilder.Password = "thrftest";
                        break;
                    }
            };
            switch (catalog)
            {
                case CatalogREDBOW.Thailis:
                    {

                        connectionStringBuilder.InitialCatalog = "Thailis";
                        break;
                    }
                case CatalogREDBOW.ThailisArc:
                    {
                        connectionStringBuilder.InitialCatalog = "ThailisArc";
                        break;
                    }
            }
            _connection = new SqlConnection();
            _connection.ConnectionString = connectionStringBuilder.ConnectionString;
        }

        public Database(SourceGREENBOW source, CatalogGREENBOW catalog)
        {
            connectionStringBuilder = new SqlConnectionStringBuilder();
            connectionStringBuilder.Clear();
            switch (source)
            {
                case SourceGREENBOW.GREENBOW:
                    {
                        connectionStringBuilder.DataSource = "greenbow";
                        connectionStringBuilder.UserID = "thrftest";
                        connectionStringBuilder.Password = "thrftest";
                        break;
                    }
            };
            switch (catalog)
            {
                case CatalogGREENBOW.ThaiKB:
                    {

                        connectionStringBuilder.InitialCatalog = "ThaiKB";
                        break;
                    }                
            }
            _connection = new SqlConnection();
            _connection.ConnectionString = connectionStringBuilder.ConnectionString;
        }

        public DataTable DoQuery(string sql)
        {
            DataTable result = new DataTable("result");
            using (var sqlAdp = new SqlDataAdapter(sql, _connection))
            {
                sqlAdp.Fill(result);
            }
            return result;
        }
    }
}