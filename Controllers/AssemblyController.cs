using ASSEMBLY_MGMT.Models;
using ASSEMBLY_MGMT.sqlManagers;
using ASSEMBLY_MGMT.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace ASSEMBLY_MGMT.Controllers
{
    [RoutePrefix("")]
    public class AssemblyController : Controller
    {
        //// GET: Assembly
        private assembly_monitor _assemblyModels = new assembly_monitor();
        private sqlAssemblyManagers _sqlManagers = new sqlAssemblyManagers();

        public AssemblyController()
        {
            _sqlManagers = new sqlAssemblyManagers();
            _assemblyModels = new assembly_monitor();
        }

        [Route("Queue")]
        public ActionResult mgmt_queue_assy()
        {
            assembly_monitor data = new assembly_monitor();
            //var getId_Queue = Request.Params.GetValues("id_queue");
            //if (getId_Queue != null)
            //{
            //    bool result = _sqlManagers.update_queue(getId_Queue.ToTypeInteger());
            //}
            data =  GetDataQueue();
            return View("mgmt_queue_assy", data);
        }

        public ActionResult RefreshTableData()
        {
            assembly_monitor data = new assembly_monitor();
            data = GetDataQueue();
            return PartialView("ListTable", data);
        }

        private assembly_monitor GetDataQueue()
        {
            var data = new assembly_monitor();
            var selectStation = Request.Params.GetValues("ddlStation");

            if (selectStation == null)
            {
                data.paraStation = "ALL";
            }
            else
            {
                data.paraStation = selectStation[0].ToString();
                var mapping_index = data.paraStation.ToTypeInteger();
            }

            ViewBag.ddlStation = data.paraStation;
            data.ListMapping = _sqlManagers.GetMappingTable();            
            data.ListQueueData = _sqlManagers.GetMappingQueue(data.paraStation.ToTypeInteger());

            if (data.ListQueueData.Count > 0)
            {
                data.selete_id_queue = data.ListQueueData.Select(v => v.id).FirstOrDefault();
                data.selete_id_serial = data.ListQueueData.Select(v => v.serial).FirstOrDefault();
                data.selete_id_part = data.ListQueueData.Select(v => v.part).FirstOrDefault();
                data.selete_id_description = data.ListQueueData.Select(v => v.description).FirstOrDefault();
            }

            return data;
        }

        [HttpPost]
        private JsonResult GetDataQueueRefresh()
        {
            var data = new assembly_monitor();
            var selectStation = Request.Params.GetValues("ddlStation");

            if (selectStation == null)
            {
                data.paraStation = "ALL";
            }
            else
            {
                data.paraStation = selectStation[0].ToString();
                var mapping_index = data.paraStation.ToTypeInteger();
            }

            ViewBag.ddlStation = data.paraStation;
            data.ListMapping = _sqlManagers.GetMappingTable();
            data.ListQueueData = _sqlManagers.GetMappingQueue(data.paraStation.ToTypeInteger());

            if (data.ListQueueData.Count > 0)
            {
                data.selete_id_queue = data.ListQueueData.Select(v => v.id).FirstOrDefault();
                data.selete_id_serial = data.ListQueueData.Select(v => v.serial).FirstOrDefault();
                data.selete_id_part = data.ListQueueData.Select(v => v.part).FirstOrDefault();
                data.selete_id_description = data.ListQueueData.Select(v => v.description).FirstOrDefault();
            }

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdatedQueueComplete(int para_idQueue,string para_idSerial)
        {
            try
            {
                bool success = _sqlManagers.update_queue(para_idQueue);
                //bool success = true;
                if (success)
                {
                    UpdatedKB(para_idSerial);
                }

                return Json(new { success });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        //[HttpPost]
        //public JsonResult UpdatedKB(int para_idQueue, string para_idSerial)
        //{
        //    try
        //    {
        //        bool success = _sqlManagers.update_queue(para_idQueue);

        //        if (success)
        //        {
        //            UpdatedKB2(para_idSerial);
        //        }

        //        return Json(new { success });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}
        public bool UpdatedKB(string para_idSerial)
        {
            bool result = false;

            result = _sqlManagers.updateWH_Pict_List(para_idSerial);

            return result;

        }

        [Route("Station")]
        public ActionResult mgmt_work_station()
        {
            assembly_monitor data = new assembly_monitor();
            data.ListMapping = _sqlManagers.GetMappingTable();

            return View("mgmt_work_station", data);
        }

        //public class PermissionUpdateDto
        //{
        //    public int Id { get; set; }
        //    public bool IsChecked { get; set; }
        //}


        [HttpPost]
        public JsonResult UpdateStation(int[] para_check)
        {
            bool reset = false;
            bool success = false;
            try
            {
                reset = _sqlManagers.reset_mapping_inactive();
                if (reset == true)
                {
                    foreach (int para in para_check)
                    {
                        success = _sqlManagers.update_mapping(para);
                    }
                }

                return Json(new { success });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult ResetMappingActive()
        {
            bool success = false;
            try
            {
                success = _sqlManagers.reset_mapping_active();
                return Json(new { success });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [Route("DEMAND")]
        public ActionResult mgmt_show_demand()
        {
            assembly_monitor data = new assembly_monitor();
            data = GetDataDemand();
            //return View();
            //assembly_monitor data = new assembly_monitor();

            //var paraStartTime = Request.Params.GetValues("startTime");
            //var paraEndTime = Request.Params.GetValues("endTime");

            //if (paraStartTime == null)
            //{
            //    data.startTme = "08:00";
            //}
            //else
            //{
            //    data.startTme = paraStartTime[0].ToString();
            //}

            //if (paraEndTime == null)
            //{
            //    data.endTme = DateTime.Now.ToString("0:HH:mm");
            //}
            //else
            //{
            //    data.endTme= paraEndTime[0].ToString();
            //}
            //    //data.startTme = paraStartTime[0].ToString();
            //    //data.endTme = paraEndTime[0].ToString();

            //data.ListAssyOrder = _sqlManagers.GetDataOrderByTime(data.startTme, data.endTme);
            //var AssyOrderByDESC = data.ListAssyOrder.OrderByDescending(s => s.count_pack_waiting).ToList();

            //data.ListAssyOrder = AssyOrderByDESC;

            //data.sum_order = data.ListAssyOrder.Select(v => v.count_order).Sum();
            //data.sum_station_1 = data.ListAssyOrder.Select(v => v.count_pack_sation1).Sum();
            //data.sum_station_2 = data.ListAssyOrder.Select(v => v.count_pack_sation2).Sum();
            //data.sum_station_3 = data.ListAssyOrder.Select(v => v.count_pack_sation3).Sum();
            //data.sum_station_4 = data.ListAssyOrder.Select(v => v.count_pack_sation4).Sum();
            //data.sum_pack = data.ListAssyOrder.Select(v => v.count_pack_total).Sum();
            //data.sum_waiting = data.ListAssyOrder.Select(v => v.count_pack_waiting).Sum();

            ////HttpContext.Response.Headers.Add("refresh", "30; url=" + Url.Action("mgmt_show_demand"));

            return View("mgmt_show_demand", data);
        }

        //[HttpGet]
        private assembly_monitor GetDataDemand()
        {
            assembly_monitor data = new assembly_monitor();

            var paraStartTime = Request.Params.GetValues("startTime");
            var paraEndTime = Request.Params.GetValues("endTime");

            if (paraStartTime == null)
            {
                data.startTme = "08:00";
            }
            else
            {
                data.startTme = paraStartTime[0].ToString();
            }

            if (paraEndTime == null)
            {
                data.endTme = DateTime.Now.ToString("HH:mm");
            }
            else
            {
                data.endTme = paraEndTime[0].ToString();
            }
            //data.startTme = paraStartTime[0].ToString();
            //data.endTme = paraEndTime[0].ToString();

            ViewBag.startTime = data.startTme;
            ViewBag.endTime = data.endTme;

            data.ListAssyOrder = _sqlManagers.GetDataOrderByTime(data.startTme, data.endTme);
            var AssyOrderByDESC = data.ListAssyOrder.OrderByDescending(s => s.count_pack_waiting).ToList();

            data.ListAssyOrder = AssyOrderByDESC;

            data.sum_order = data.ListAssyOrder.Select(v => v.count_order).Sum();
            data.sum_station_1 = data.ListAssyOrder.Select(v => v.count_pack_sation1).Sum();
            data.sum_station_2 = data.ListAssyOrder.Select(v => v.count_pack_sation2).Sum();
            data.sum_station_3 = data.ListAssyOrder.Select(v => v.count_pack_sation3).Sum();
            data.sum_station_4 = data.ListAssyOrder.Select(v => v.count_pack_sation4).Sum();
            data.sum_pack = data.ListAssyOrder.Select(v => v.count_pack_total).Sum();
            data.sum_waiting = data.ListAssyOrder.Select(v => v.count_pack_waiting).Sum();

            //return Json(data, JsonRequestBehavior.AllowGet);
            return data;
        }

        private JsonResult GetDataDemandJson()
        {
            assembly_monitor data = new assembly_monitor();

            var paraStartTime = Request.Params.GetValues("startTime");
            var paraEndTime = Request.Params.GetValues("endTime");

            if (paraStartTime == null)
            {
                data.startTme = "08:00";
            }
            else
            {
                data.startTme = paraStartTime[0].ToString();
            }

            if (paraEndTime == null)
            {
                data.endTme = DateTime.Now.ToString("HH:mm");
            }
            else
            {
                data.endTme = paraEndTime[0].ToString();
            }
            //data.startTme = paraStartTime[0].ToString();
            //data.endTme = paraEndTime[0].ToString();

            data.ListAssyOrder = _sqlManagers.GetDataOrderByTime(data.startTme, data.endTme);
            var AssyOrderByDESC = data.ListAssyOrder.OrderByDescending(s => s.count_pack_waiting).ToList();

            data.ListAssyOrder = AssyOrderByDESC;

            data.sum_order = data.ListAssyOrder.Select(v => v.count_order).Sum();
            data.sum_station_1 = data.ListAssyOrder.Select(v => v.count_pack_sation1).Sum();
            data.sum_station_2 = data.ListAssyOrder.Select(v => v.count_pack_sation2).Sum();
            data.sum_station_3 = data.ListAssyOrder.Select(v => v.count_pack_sation3).Sum();
            data.sum_station_4 = data.ListAssyOrder.Select(v => v.count_pack_sation4).Sum();
            data.sum_pack = data.ListAssyOrder.Select(v => v.count_pack_total).Sum();
            data.sum_waiting = data.ListAssyOrder.Select(v => v.count_pack_waiting).Sum();

            return Json(data, JsonRequestBehavior.AllowGet);
            //return data;
        }

        [Route("DEMAND_BY_STATION")]
        public ActionResult mgmt_report_by_station()
        {
            assembly_monitor data = new assembly_monitor();
            data = GetDataDemandByStation();

            data.sum_order_by_station = data.ListAssyOrderByStations.Select(v => v.count_order).Sum();
            data.sum_pack_by_station = data.ListAssyOrderByStations.Select(v => v.count_pack_sation).Sum();
            data.sum_waiting_by_station = data.ListAssyOrderByStations.Select(v => v.count_pack_waiting).Sum();

            HttpContext.Response.Headers.Add("refresh", "30; url=" + Url.Action("mgmt_report_by_station"));

            return View("mgmt_report_by_station", data);
        }

        private assembly_monitor GetDataDemandByStation()
        {
            var data = new assembly_monitor();
            var selectStation = Request.Params.GetValues("ddlStation");

            if (selectStation == null)
            {
                data.paraStation = "ALL";
            }
            else
            {
                data.paraStation = selectStation[0].ToString();
                var mapping_index = data.paraStation.ToTypeInteger();
            }

            ViewBag.ddlStation = data.paraStation;
            data.ListMapping = _sqlManagers.GetMappingTable();
            data.ListAssyOrderByStations = _sqlManagers.GetDataOrderByStation(data.paraStation.ToTypeInteger());
            //data.ListAssyOrderByStations.OrderByDescending(s => s.count_pack_waiting);
            
            return data;
        }

        public ActionResult mgmt_bth_data()
        {
            // Get current control
            var control = _sqlManagers.GetQControl();
            if (control == null)
                return Json(new { success = false, message = "QControl table is empty!" }, JsonRequestBehavior.AllowGet);

            DateTime? currentSNDate = null;
            if (!string.IsNullOrEmpty(control.SerialNumber))
            {
                currentSNDate = control.UpdatedDate;
            }

            // Get next SN record
            var nextSNRecord = _sqlManagers.GetNextTrackingSN(currentSNDate);
            if (nextSNRecord == null)
            {
                return Json(new { success = false, message = "No new SN found in track_history!" }, JsonRequestBehavior.AllowGet);
            }



            return Json(new
            {
                success = true,
                NextSN = nextSNRecord.Serial,
                NextSNDate = nextSNRecord.Last_Maint,
                //NextIndex = nextIndexMapping.IndexNo,
                //MappedValue = nextIndexMapping.MappedValue
            }, JsonRequestBehavior.AllowGet);
        }
    }
}