using ASSEMBLY_MGMT.Models;
using ASSEMBLY_MGMT.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using static ASSEMBLY_MGMT.Models.assembly_monitor;

namespace ASSEMBLY_MGMT.sqlManagers
{
    public class sqlAssemblyManagers
    {
        private Database databaseREDBOW;

        private Database database;

        public sqlAssemblyManagers()
        {
            databaseREDBOW = new Database(Database.SourceREDBOW.REDBOW, Database.CatalogREDBOW.Thailis);
            database = new Database(Database.SourceGREENBOW.GREENBOW, Database.CatalogGREENBOW.ThaiKB);
        }

        public List<list_queue_data> GetMappingQueue(int id_mapping)
        {
            DataTable tmpTable = new DataTable();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            List<list_queue_data> result = new List<list_queue_data>();
            string queryStr = @"SELECT
	                                 qh.Id
	                                ,qh.SerialNumber
	                                ,st.part
	                                ,kc.description
	                                ,qh.CreatedDate
	                                ,isnull(qh.Completed,0) AS Completed	
                                FROM QControlHistory qh
                                INNER JOIN serial_track_delete st ON qh.SerialNumber = st.serial
                                LEFT OUTER JOIN KBStructure ks ON ks.class_structure_id = 14 AND st.part = ks.part
                                LEFT OUTER JOIN KBComponent kc ON ks.component = kc.component 
                                INNER JOIN KBPart kp ON kc.component = kp.component AND kp.route_id = 19 AND kp.activated = 1
                                WHERE isnull(qh.Completed,0) = 0
                                  AND qh.MappedValue = @id_mapping
                                ORDER BY qh.CreatedDate ASC";

            queryParms.Add(new SqlParameter("@id_mapping", id_mapping));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new list_queue_data
                    {
                        id = Convert.ToInt32(row["Id"]),
                        serial = row["SerialNumber"].ToTypeString(),
                        part = row["part"].ToTypeString(),                        
                        description = row["description"].ToTypeString(),
                        created_date = row["CreatedDate"].ToTypeString()
                    });
                }
            }

            return result;
        }

        public List<item_sub_module> GetItemQueue(int id_item)
        {
            DataTable tmpTable = new DataTable();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            List<item_sub_module> result = new List<item_sub_module>();
            string queryStr = @"SELECT
	                             qh.Id
	                            ,qh.SerialNumber
	                            ,st.part
	                            ,kc.description
	                            ,qh.CreatedDate
	                            ,isnull(qh.Completed,0) AS Completed	
                            FROM QControlHistory qh
                            INNER JOIN serial_track_delete st ON qh.SerialNumber = st.serial
                            LEFT OUTER JOIN KBStructure ks ON ks.class_structure_id = 14 AND st.part = ks.part
                            LEFT OUTER JOIN KBComponent kc ON ks.component = kc.component 
                            LEFT OUTER JOIN KBComponent kc ON ks.component = kc.component
                            INNER JOIN KBPart kp ON kc.component = kp.component AND kp.route_id = 19 AND kp.activated = 1
                            WHERE qh.Id = @id
                            ORDER BY qh.CreatedDate ASC";

            queryParms.Add(new SqlParameter("@id_item", id_item));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new item_sub_module
                    {
                        item_id = Convert.ToInt32(row["Id"]),
                        item_serial = row["SerialNumber"].ToTypeString(),
                        item_part = row["part"].ToTypeString(),
                        item_description = row["description"].ToTypeString()
                    });
                }
            }

            return result;
        }

        public List<list_mapping_table_data> GetMappingTable()
        {
            DataTable tmpTable = new DataTable();
            List<list_mapping_table_data> result = new List<list_mapping_table_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            string queryStr = @"SELECT   Id AS mapping_id
		                                ,IndexNo AS mapping_index_no
		                                ,MappedValue AS mapping_table_no
		                                ,'Station : ' + CAST(MappedValue AS VARCHAR) AS mapping_station
		                                ,IsActive AS mapping_active
                                FROM QIndexMapping";

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new list_mapping_table_data
                    {
                        mapping_id = row["mapping_id"].ToTypeInteger(),
                        mapping_index_no = row["mapping_index_no"].ToTypeInteger(),
                        mapping_table_no = row["mapping_table_no"].ToTypeInteger(),
                        mapping_station = row["mapping_station"].ToString(),
                        mapping_active = Convert.ToBoolean(row["mapping_active"])
                    });
                }
            }
            return result;
        }

        public Boolean update_queue(int id_queue)
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();

            string queryStr = @"UPDATE QControlHistory
                                   SET Completed = 1
                                      ,UpdatedDate = GETDATE()
                                 WHERE Id = @id_queue";
            queryParms.Add(new SqlParameter("@id_queue", id_queue));

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.CommandType = CommandType.Text;

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);

                result = true;
            }

            return result;
        }

        public Boolean reset_mapping_inactive()
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();

            string queryStr = @"UPDATE QIndexMapping
                                   SET IsActive = 0"; 

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.CommandType = CommandType.Text;

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);

                result = true;
            }

            return result;
        }

        public Boolean reset_mapping_active()
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();

            string queryStr = @"UPDATE QIndexMapping
                                   SET IsActive = 1";

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.CommandType = CommandType.Text;

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);

                result = true;
            }

            return result;
        }
       
        public Boolean update_mapping(int id_mapping)
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();

            string queryStr = @"UPDATE QIndexMapping
                                   SET IsActive = 1
                                 WHERE Id = @id_mapping";
            queryParms.Add(new SqlParameter("@id_mapping", id_mapping));

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.CommandType = CommandType.Text;

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);

                result = true;
            }

            return result;
        }

        public Boolean updateWH_Pict_List(string para_serial)
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"DD_ASSY_M_PART_UPDATE_WHPickList";

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@para_serial", para_serial));

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);                

                 if (tmpTable.Rows.Count > 0)
                {
                    result = true;
                }
                
            }

            return result;
        }
        
        public Boolean Update_DD_ASSY_M_Part(string para_serial)
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"DD_ASSY_M_PART_UPDATE_WHPickList";

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@para_serial", para_serial));

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);

                if (tmpTable.Rows.Count > 0)
                {
                    result = true;
                }

            }

            return result;
        }

        public List<list_assy_order_data> GetDataOrder()
        {
            DataTable tmpTable = new DataTable();
            List<list_assy_order_data> result = new List<list_assy_order_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            string queryStr = @"SELECT    part 
		                                , description
		                                , SUM(assy_order) AS assy_order
		                                , SUM(mapping1) AS mapping1
		                                , SUM(mapping2) AS mapping2
		                                , SUM(mapping3) AS mapping3
		                                , SUM(mapping4) AS mapping4
		                                , SUM(mapping1) + SUM(mapping2) + SUM(mapping3) + SUM(mapping4) AS pack_total
		                                , SUM(assy_order) - (SUM(mapping1) + SUM(mapping2) + SUM(mapping3) + SUM(mapping4)) AS pack_waiting
                                FROM 
	                                 (SELECT 
			                                 part
			                                ,description	
			                                ,COUNT(serial) AS assy_order
			                                ,CASE WHEN (MappedValue = 1) THEN SUM(Completed) ELSE 0 END AS mapping1
			                                ,CASE WHEN (MappedValue = 2) THEN SUM(Completed) ELSE 0 END AS mapping2
			                                ,CASE WHEN (MappedValue = 3) THEN SUM(Completed) ELSE 0 END AS mapping3
			                                ,CASE WHEN (MappedValue = 4) THEN SUM(Completed) ELSE 0 END AS mapping4
			
	                                 FROM
		                                 (SELECT 
				                                 st.serial
				                                ,st.part
				                                ,st.last_maint
				                                ,st.serial_issue_date	  
				                                ,qh.SerialNumber
				                                --,st.part
				                                ,kc.description	
				                                ,qh.MappedValue
				                                ,CAST((CASE WHEN isnull(qh.Completed,0) = 0 THEN 0 ELSE 1 END) AS INT) AS Completed
			                                  FROM serial_track_delete st
			                                  INNER JOIN QControlHistory qh ON qh.SerialNumber = st.serial
			                                  LEFT OUTER JOIN KBStructure ks ON ks.class_structure_id = 14 AND st.part = ks.part
			                                  LEFT OUTER JOIN KBComponent kc ON ks.component = kc.component 
			                                 INNER JOIN KBPart kp ON kc.component = kp.component AND kp.route_id = 19 AND kp.activated = 1
			                                 WHERE store_location like 'DDBRTH%'
			                                   AND serial_issue_date >= DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE())) + '08:00'
			                                   AND serial_issue_date < DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE()+1)) + '08:00')v1
	                                GROUP BY part, description, MappedValue)v2
                                GROUP BY part, description";

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new list_assy_order_data
                    {
                        part = row["part"].ToString(),
                        description = row["description"].ToString(),
                        count_order = row["assy_order"].ToTypeInteger(),
                        count_pack_sation1 = row["mapping1"].ToTypeInteger(),
                        count_pack_sation2 = row["mapping2"].ToTypeInteger(),
                        count_pack_sation3 = row["mapping3"].ToTypeInteger(),
                        count_pack_sation4 = row["mapping4"].ToTypeInteger(),
                        count_pack_total = row["pack_total"].ToTypeInteger(),
                        count_pack_waiting = row["pack_waiting"].ToTypeInteger()
                    });
                }
            }
            return result;
        
        }

        public List<list_assy_order_data> GetDataOrderByTime(string startTime, string endTime)
        {
            DataTable tmpTable = new DataTable();
            List<list_assy_order_data> result = new List<list_assy_order_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            string queryStr = @"SELECT    part 
		                                , description
		                                , SUM(assy_order) AS assy_order
		                                , SUM(mapping1) AS mapping1
		                                , SUM(mapping2) AS mapping2
		                                , SUM(mapping3) AS mapping3
		                                , SUM(mapping4) AS mapping4
		                                , SUM(mapping1) + SUM(mapping2) + SUM(mapping3) + SUM(mapping4) AS pack_total
		                                , SUM(assy_order) - (SUM(mapping1) + SUM(mapping2) + SUM(mapping3) + SUM(mapping4)) AS pack_waiting
                                FROM 
	                                 (SELECT 
			                                 part
			                                ,description	
			                                ,COUNT(serial) AS assy_order
			                                ,CASE WHEN (MappedValue = 1) THEN SUM(Completed) ELSE 0 END AS mapping1
			                                ,CASE WHEN (MappedValue = 2) THEN SUM(Completed) ELSE 0 END AS mapping2
			                                ,CASE WHEN (MappedValue = 3) THEN SUM(Completed) ELSE 0 END AS mapping3
			                                ,CASE WHEN (MappedValue = 4) THEN SUM(Completed) ELSE 0 END AS mapping4
			
	                                 FROM
		                                 (SELECT 
				                                 st.serial
				                                ,st.part
				                                ,st.last_maint
				                                ,st.serial_issue_date	  
				                                ,qh.SerialNumber
				                                --,st.part
				                                ,kc.description	
				                                ,qh.MappedValue
				                                ,CAST((CASE WHEN isnull(qh.Completed,0) = 0 THEN 0 ELSE 1 END) AS INT) AS Completed
			                                  FROM serial_track_delete st
			                                  INNER JOIN QControlHistory qh ON qh.SerialNumber = st.serial
			                                  LEFT OUTER JOIN KBStructure ks ON ks.class_structure_id = 14 AND st.part = ks.part
			                                  LEFT OUTER JOIN KBComponent kc ON ks.component = kc.component 
			                                 INNER JOIN KBPart kp ON kc.component = kp.component AND kp.route_id = 19 AND kp.activated = 1
			                                 WHERE store_location like 'DDBRTH%'
			                                   AND serial_issue_date >= DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE())) + @startTime
			                                   AND serial_issue_date <= DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE())) + @endTime)v1
	                                GROUP BY part, description, MappedValue)v2
                                GROUP BY part, description";

            queryParms.Add(new SqlParameter("@startTime", startTime));
            queryParms.Add(new SqlParameter("@endTime", endTime));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new list_assy_order_data
                    {
                        part = row["part"].ToString(),
                        description = row["description"].ToString(),
                        count_order = row["assy_order"].ToTypeInteger(),
                        count_pack_sation1 = row["mapping1"].ToTypeInteger(),
                        count_pack_sation2 = row["mapping2"].ToTypeInteger(),
                        count_pack_sation3 = row["mapping3"].ToTypeInteger(),
                        count_pack_sation4 = row["mapping4"].ToTypeInteger(),
                        count_pack_total = row["pack_total"].ToTypeInteger(),
                        count_pack_waiting = row["pack_waiting"].ToTypeInteger()
                    });
                }
            }
            return result;

        }

        public List<list_assy_order_by_station> GetDataOrderByStation(int mapping_station)
        {
            DataTable tmpTable = new DataTable();
            List<list_assy_order_by_station> result = new List<list_assy_order_by_station>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            string queryStr = @"SELECT    part 
	                                    , description
	                                    , SUM(assy_order) AS assy_order
	                                    , SUM(mapping) AS mapping
	                                    , SUM(assy_order) - SUM(mapping) AS pack_waiting
                                    FROM 
	                                    (SELECT 
			                                    part
		                                    ,description	
		                                    ,COUNT(serial) AS assy_order
		                                    , SUM(Completed) AS mapping
	                                    FROM
		                                    (SELECT 
				                                    st.serial
			                                    ,st.part
			                                    ,st.last_maint
			                                    ,st.serial_issue_date	  
			                                    ,qh.SerialNumber
			                                    --,st.part
			                                    ,kc.description	
			                                    ,qh.MappedValue
			                                    ,CAST((CASE WHEN isnull(qh.Completed,0) = 0 THEN 0 ELSE 1 END) AS INT) AS Completed
			                                    FROM serial_track_delete st
			                                    INNER JOIN QControlHistory qh ON qh.SerialNumber = st.serial
			                                    LEFT OUTER JOIN KBStructure ks ON ks.class_structure_id = 14 AND st.part = ks.part
			                                    LEFT OUTER JOIN KBComponent kc ON ks.component = kc.component 
			                                    INNER JOIN KBPart kp ON kc.component = kp.component AND kp.route_id = 19 AND kp.activated = 1
			                                    WHERE store_location like 'DDBRTH%'
			                                    AND serial_issue_date >= DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE())) + '08:00'
			                                    AND serial_issue_date < DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE()+1)) + '08:00'
			                                    AND MappedValue = @mapping_station)v1
                                    GROUP BY part, description, MappedValue)v2
                                    GROUP BY part, description
                                    ORDER BY SUM(assy_order) - SUM(mapping) DESC";

            queryParms.Add(new SqlParameter("@mapping_station", mapping_station));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new list_assy_order_by_station
                    {
                        part = row["part"].ToString(),
                        description = row["description"].ToString(),
                        count_order = row["assy_order"].ToTypeInteger(),
                        count_pack_sation = row["mapping"].ToTypeInteger(),
                        count_pack_waiting = row["pack_waiting"].ToTypeInteger()
                    });
                }
            }
            return result;

        }

        public QControlModel GetQControl()
        {
            string query = "SELECT TOP 1 Id, SerialNumber, IndexCurrent, MaxIndex,UpdatedDate FROM QControl";
            DataTable dt = new DataTable();
            using (var da = new SqlDataAdapter(query, databaseREDBOW.Connection))
            {
                da.Fill(dt);
                if (dt.Rows.Count == 0) return null;

                var row = dt.Rows[0];
                return new QControlModel
                {
                    Id = Convert.ToInt32(row["Id"]),
                    SerialNumber = row["SerialNumber"]?.ToString(),
                    IndexCurrent = row["IndexCurrent"] != DBNull.Value ? (int?)Convert.ToInt32(row["IndexCurrent"]) : null,
                    MaxIndex = Convert.ToInt32(row["MaxIndex"]),
                    UpdatedDate = Convert.ToDateTime(row["UpdatedDate"])

                };
            }
        }

        public TrackingHistoryModel GetNextTrackingSN(DateTime? afterDate = null)
        {
            string query;
            if (afterDate == null)
            {
                // Get the latest record if no date specified
                query = @"  SELECT TOP 1 Serial, Last_Maint
                            FROM track_history
                            WHERE Store_Location = 'DDBRTH' 
                            ORDER BY Last_Maint DESC";
            }
            else
            {
                // Get the next record strictly after afterDate (millisecond precision)
                query = @"  SELECT TOP 1 Serial, Last_Maint
                            FROM track_history
                            WHERE Store_Location = 'DDBRTH' 
                              AND Last_Maint > @AfterDate
                            ORDER BY Last_Maint ASC";
            }

            DataTable dt = new DataTable();
            using (var cmd = new SqlCommand(query, database.Connection))
            {
                if (afterDate != null)
                {
                    // Ensure SqlParameter uses DateTime2 for full precision
                    var param = new SqlParameter("@AfterDate", System.Data.SqlDbType.DateTime2)
                    {
                        Value = afterDate.Value
                    };
                    cmd.Parameters.Add(param);
                }

                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new TrackingHistoryModel
            {
                Serial = row["Serial"].ToString(),
                Last_Maint = row["Last_Maint"] != DBNull.Value
                    ? Convert.ToDateTime(row["Last_Maint"])
                    : DateTime.MinValue
            };
        }
    }
}