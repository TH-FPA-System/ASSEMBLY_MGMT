using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ASSEMBLY_MGMT.Models
{   
    public class list_queue_data
    {
        public int id { get; set; } = 0;
        public string serial { get; set; }
        public string part { get; set; }
        public string description { get; set; }       
        public string created_date { get; set; }
    }

    public class item_sub_module
    {
        public int item_id { get; set; } = 0;
        public string item_serial { get; set; }
        public string item_part { get; set; }
        public string item_description { get; set; }
    }

    public class list_mapping_table_data
    {
        public int mapping_id { get; set; } = 0;
        public int mapping_index_no { get; set; } = 0;
        public int mapping_table_no { get; set; } = 0;
        public string mapping_station { get; set; }
        public bool mapping_active {  get; set; }
    }

    public class list_assy_order_data
    {
        public string part {  set; get; }
        public string description { set; get; }
        public int count_order { get; set; } = 0;
        public int count_pack_sation1 { get; set; } = 0;
        public int count_pack_sation2 { get; set; } = 0;
        public int count_pack_sation3 { get; set; } = 0;
        public int count_pack_sation4 { get; set; } = 0;
        public int count_pack_total { get; set; } = 0;
        public int count_pack_waiting { get; set;} = 0;
    }

    public class list_assy_order_by_station
    {
        public string part { set; get; }
        public string description { set; get; }
        public int count_order { get; set; } = 0;
        public int count_pack_sation { get; set; } = 0;
        public int count_pack_waiting { get; set; } = 0;
    }

    public class assembly_monitor
    {
        public int irow { get; set; } = 0;
        public List<list_queue_data> ListQueueData { get; set; }
        public List<item_sub_module> ItemSubModule { get; set; } 
        public List<list_mapping_table_data> ListMapping {  get; set; }
        public List<list_assy_order_data> ListAssyOrder {  get; set; }
        public List<list_assy_order_by_station> ListAssyOrderByStations { get; set; }   
        public string paraStation { get; set; }
        public int selete_id_queue { get; set; } = 0;
        public string selete_id_serial {  get; set; }
        public string selete_id_part { get; set; }
        public string selete_id_description { get; set; }


        // summary order & pack
        public int sum_order { get; set; } = 0;
        public int sum_station_1 {  get; set; } = 0;
        public int sum_station_2 { get; set; } = 0;
        public int sum_station_3 { get; set; } = 0;
        public int sum_station_4 { get; set; } = 0;
        public int sum_pack {  get; set; } = 0;
        public int sum_waiting { get; set; } = 0;



        // summary order & pack by station
        public int sum_order_by_station { get; set; } = 0;
        //public int sum_station_by_station { get; set; } = 0;
        public int sum_pack_by_station { get; set; } = 0;
        public int sum_waiting_by_station { get; set; } = 0;

        public string startTme { get; set; }
        public string endTme { get; set; }


        public class QControlModel
        {
            public int Id { get; set; }
            public string SerialNumber { get; set; }
            public int? IndexCurrent { get; set; }
            public int MaxIndex { get; set; }
            public DateTime UpdatedDate { get; set; }
        }

        public class TrackingHistoryModel
        {
            public string Serial { get; set; }
            public string Store_Location { get; set; }
            public DateTime Last_Maint { get; set; }
        }

        public assembly_monitor()
        {
            ListQueueData = new List<list_queue_data>();
            ItemSubModule = new List<item_sub_module>();
            ListMapping = new List<list_mapping_table_data>();
            ListAssyOrder = new List<list_assy_order_data>();
            ListAssyOrderByStations = new List<list_assy_order_by_station>();
        }
    }
    
}