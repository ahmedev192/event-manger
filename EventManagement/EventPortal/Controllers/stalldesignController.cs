using Event.Controllers;
using Event.Core.Entities.DTO;
using Event.Core.Entities.Enums;
using EventPortal.Manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace EventPortal.Controllers
{
    public class stalldesignController : CenBaseController
    {
        private readonly IConfiguration _configuration;
        private readonly string PortalUrl;
        private readonly string ServiceURL;
        private readonly string ServiceApiURL;
        GeneralEntity clsgen = new GeneralEntity();
        string constr = "";
        CenCommonManager<eventmasterDTO> cm = new CenCommonManager<eventmasterDTO>();

        public stalldesignController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IConfiguration configuration)
        {
            _configuration = configuration;
            PortalUrl = _configuration.GetValue<string>("MySettings:PortalUrl");
            ServiceURL = _configuration.GetValue<string>("MySettings:MasterUrl");
            constr = _configuration.GetConnectionString("DefaultConnection");
            ServiceApiURL = ServiceURL + "eventmaster/";
        }

        public async Task<IActionResult> Index(string id)
        {
            stalldesignViewModel model = new stalldesignViewModel();

            string sqlstr = "";
            DataTable dt;
            try
            {

                if (!String.IsNullOrEmpty(id))
                {
                    sqlstr = "";
                    sqlstr = " select stallbooking.bookingid,stallbooking.bookingcode,stallbooking.bookingdate,clientname,cityname,statename,contactperson,eventname,hallno,sectionname,stallno,area,stallbookinglist.bookingamt,receiptamt,pendamt " +
                                        " from stallbooking " +
                                        " inner join stallbookinglist on (stallbooking.bookingid=stallbookinglist.bookingid) " +
                                        " where stallbooking.bookingid='" + id + "' ";
                    dt = clsgen.FillDataTable(sqlstr, "stall", constr);
                    if (dt.Rows.Count > 0)
                    {
                        model.bookingid = Guid.Parse(clsgen.Null2Str(dt.Rows[0]["bookingid"]));
                        model.bookingcode = clsgen.Null2Str(dt.Rows[0]["bookingcode"]);
                        model.bookingdate = Convert.ToDateTime(dt.Rows[0]["bookingdate"]);
                        model.bookingdt = Convert.ToDateTime(dt.Rows[0]["bookingdate"]).ToString("dd/MM/yyyy");

                        model.clientname = clsgen.Null2Str(dt.Rows[0]["clientname"]);
                        model.cityname = clsgen.Null2Str(dt.Rows[0]["cityname"]);
                        model.statename = clsgen.Null2Str(dt.Rows[0]["statename"]);
                        model.contactperson = clsgen.Null2Str(dt.Rows[0]["contactperson"]);
                        model.eventname = clsgen.Null2Str(dt.Rows[0]["eventname"]);
                        model.hallno = clsgen.Null2Str(dt.Rows[0]["hallno"]);
                        model.sectionname = clsgen.Null2Str(dt.Rows[0]["sectionname"]);
                        model.stallno = clsgen.Null2Str(dt.Rows[0]["stallno"]);
                        model.area = clsgen.Null2Str(dt.Rows[0]["area"]);
                        model.bookingamt = clsgen.Null2Dbl(dt.Rows[0]["bookingamt"]);
                        model.receiptamt = clsgen.Null2Dbl(dt.Rows[0]["receiptamt"]);
                        model.pendamt = clsgen.Null2Dbl(dt.Rows[0]["pendamt"]);
                    }

                    // Room size (in inches) from `stallbooking` -> `stallmaster`.
                    model.gridInches = 1; // default grid size; user can change in the UI.
                    sqlstr = " select stallmaster.stallsize1 as roomwidthinches, stallmaster.stallsize2 as roomdepthinches " +
                              " from stallbooking " +
                              " inner join stallmaster on (stallbooking.stallid=stallmaster.stallid) " +
                              " where stallbooking.bookingid='" + id + "' ";
                    dt = clsgen.FillDataTable(sqlstr, "stallmaster", constr);
                    if (dt.Rows.Count > 0)
                    {
                        model.roomWidthInches = clsgen.Null2lng(dt.Rows[0]["roomwidthinches"]);
                        model.roomDepthInches = clsgen.Null2lng(dt.Rows[0]["roomdepthinches"]);
                    }

                    // Active inventory items from `inventorymaster` (rectangles to place).
                    model.inventoryItems = new List<roomdesigninventoryitemDTO>();
                    sqlstr = " select id,itemcode,itemname,itemlength,itemwidth,itemprice,recstatus " +
                              " from inventorymaster " +
                              " where isnull(recstatus,'')='Active' ";
                    dt = clsgen.FillDataTable(sqlstr, "inventorymaster", constr);
                    if (dt.Rows.Count > 0)
                    {
                        for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                        {
                            model.inventoryItems.Add(new roomdesigninventoryitemDTO
                            {
                                inventoryId = Guid.Parse(clsgen.Null2Str(dt.Rows[cnt]["id"])),
                                itemcode = clsgen.Null2Str(dt.Rows[cnt]["itemcode"]),
                                itemname = clsgen.Null2Str(dt.Rows[cnt]["itemname"]),
                                // Map InventoryMaster -> canvas:
                                // - `itemlength` => X width
                                // - `itemwidth`  => Y depth
                                widthInches = clsgen.Null2lng(dt.Rows[cnt]["itemlength"]),
                                depthInches = clsgen.Null2lng(dt.Rows[cnt]["itemwidth"]),
                                itemprice = clsgen.Null2Dbl(dt.Rows[cnt]["itemprice"])
                            });
                        }
                    }

                    // Previously saved room layout (optional).
                    model.jsonLayout = "";
                    sqlstr = " select JsonLayout " +
                              " from roomdesign " +
                              " where AllocationId='" + id + "' ";
                    try
                    {
                        dt = clsgen.FillDataTable(sqlstr, "roomdesign", constr);
                        if (dt.Rows.Count > 0)
                        {
                            model.jsonLayout = clsgen.Null2Str(dt.Rows[0]["JsonLayout"]);
                        }
                    }
                    catch
                    {
                        model.jsonLayout = "";
                    }

                }

            }
            catch (Exception ex)
            {

                throw;
            }

            return View(model);
        }

        public class saveRoomDesignRequest
        {
            // `AllocationId` is the booking id coming from the URL.
            public Guid allocationId { get; set; }
            // Room layout JSON (kept as serialized JSON string).
            public string jsonLayout { get; set; }
        }

        [HttpPost]
        public async Task<JsonResult> SaveLayout([FromBody] saveRoomDesignRequest request)
        {
            try
            {
                if (request == null || request.allocationId == Guid.Empty)
                {
                    Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Json("AllocationId is required.");
                }

                var jsonLayout = request.jsonLayout ?? "{}";

                // NOTE: `roomdesign` table is created by a separate SQL script (roomdesign).
                string sqlstr = @"
IF EXISTS (SELECT 1 FROM roomdesign WHERE AllocationId = @AllocationId)
BEGIN
    UPDATE roomdesign
    SET JsonLayout = @JsonLayout,
        ModifiedOn = GETDATE()
    WHERE AllocationId = @AllocationId;
END
ELSE
BEGIN
    INSERT INTO roomdesign (DesignId, AllocationId, JsonLayout, ModifiedOn)
    VALUES (@DesignId, @AllocationId, @JsonLayout, GETDATE());
END";

                using (var con = new SqlConnection(constr))
                {
                    await con.OpenAsync();

                    // Authoritative stall size from DB — room dimensions are not client-editable.
                    long roomWIn = 0, roomDIn = 0;
                    const string sqlRoom = @"
SELECT stallmaster.stallsize1 AS roomwidthinches, stallmaster.stallsize2 AS roomdepthinches
FROM stallbooking
INNER JOIN stallmaster ON (stallbooking.stallid = stallmaster.stallid)
WHERE stallbooking.bookingid = @AllocationId";
                    using (var cmdRoom = new SqlCommand(sqlRoom, con))
                    {
                        cmdRoom.Parameters.AddWithValue("@AllocationId", request.allocationId);
                        using (var rdr = await cmdRoom.ExecuteReaderAsync())
                        {
                            if (await rdr.ReadAsync())
                            {
                                if (rdr["roomwidthinches"] != DBNull.Value)
                                    roomWIn = Convert.ToInt64(rdr["roomwidthinches"]);
                                if (rdr["roomdepthinches"] != DBNull.Value)
                                    roomDIn = Convert.ToInt64(rdr["roomdepthinches"]);
                            }
                        }
                    }

                    if (roomWIn > 0 && roomDIn > 0)
                    {
                        try
                        {
                            var root = JObject.Parse(string.IsNullOrWhiteSpace(jsonLayout) ? "{}" : jsonLayout);
                            var room = root["room"] as JObject ?? new JObject();
                            room["widthInches"] = roomWIn;
                            room["depthInches"] = roomDIn;
                            root["room"] = room;
                            jsonLayout = root.ToString(Formatting.None);
                        }
                        catch (JsonException)
                        {
                            // Keep original payload if it is not valid JSON.
                        }
                    }

                    // Parse layout to aggregate qty per inventoryId for `stallbookinginventory`.
                    JObject layoutRoot;
                    try
                    {
                        layoutRoot = JObject.Parse(string.IsNullOrWhiteSpace(jsonLayout) ? "{}" : jsonLayout);
                    }
                    catch (JsonException)
                    {
                        Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Json("Invalid JsonLayout payload.");
                    }

                    var itemsArray = layoutRoot["items"] as JArray ?? new JArray();

                    var inventoryAgg = itemsArray
                        .Where(t => t != null && t["inventoryId"] != null)
                        .Select(t =>
                        {
                            var invId = Guid.TryParse(t["inventoryId"]?.ToString(), out var g) ? g : Guid.Empty;
                            var qty = 1; // each JSON instance is one placed rectangle
                            var itempriceToken = t["itemprice"];
                            decimal itemprice = 0;
                            try
                            {
                                if (itempriceToken != null && itempriceToken.Type != JTokenType.Null)
                                {
                                    itemprice = Convert.ToDecimal(itempriceToken.ToString());
                                }
                            }
                            catch
                            {
                                itemprice = 0;
                            }
                            return new { invId, qty, itemprice };
                        })
                        .Where(x => x.invId != Guid.Empty)
                        .GroupBy(x => x.invId)
                        .Select(g => new
                        {
                            inventoryId = g.Key,
                            qty = g.Sum(x => x.qty),
                            // Assumes itemprice is constant per inventoryId.
                            itemprice = g.First().itemprice
                        })
                        .ToList();

                    using (var tx = con.BeginTransaction())
                    {
                        using (var cmd = new SqlCommand(sqlstr, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@AllocationId", request.allocationId);
                            cmd.Parameters.AddWithValue("@JsonLayout", jsonLayout);
                            cmd.Parameters.AddWithValue("@DesignId", Guid.NewGuid());
                            await cmd.ExecuteNonQueryAsync();
                        }

                        // Refresh aggregated inventory rows for this booking.
                        const string sqlDelInv = "DELETE FROM stallbookinginventory WHERE bookingid = @AllocationId";
                        using (var cmdDel = new SqlCommand(sqlDelInv, con, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@AllocationId", request.allocationId);
                            await cmdDel.ExecuteNonQueryAsync();
                        }

                        const string sqlInsInv = @"
INSERT INTO stallbookinginventory (bookingid, inventoryid, qty, itemprice)
VALUES (@AllocationId, @InventoryId, @Qty, @ItemPrice);";

                        foreach (var row in inventoryAgg)
                        {
                            using (var cmdIns = new SqlCommand(sqlInsInv, con, tx))
                            {
                                cmdIns.Parameters.AddWithValue("@AllocationId", request.allocationId);
                                cmdIns.Parameters.AddWithValue("@InventoryId", row.inventoryId);
                                cmdIns.Parameters.AddWithValue("@Qty", row.qty);
                                cmdIns.Parameters.AddWithValue("@ItemPrice", row.itemprice);
                                await cmdIns.ExecuteNonQueryAsync();
                            }
                        }

                        tx.Commit();
                    }
                }

                Response.StatusCode = (int)HttpStatusCode.OK;
                return Json(Event.Core.Resources.EventPortal.success_message);
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                var msg = ex.Message ?? "Save failed.";
                if (msg.IndexOf("roomdesign", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    msg.IndexOf("Invalid object name", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Json("Database table `roomdesign` is missing. Run `create_roomdesign_table.sql` first.");
                }

                if (msg.IndexOf("stallbookinginventory", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    msg.IndexOf("Invalid object name", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Json("Database table `stallbookinginventory` is missing. Run `create_stallbookinginventory_table.sql` first.");
                }

                if (msg.IndexOf("Could not open a connection", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("Login failed", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Json("Database connection error while saving the room design. Try again or contact your admin.");
                }

                return Json(msg);
            }
        }

    }
}
