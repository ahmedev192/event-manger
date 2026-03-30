using System;
using System.Collections.Generic;

namespace Event.Core.Entities.DTO
{
    public class roomdesigninventoryitemDTO
    {
        public Guid inventoryId { get; set; }
        public string itemcode { get; set; }
        public string itemname { get; set; }
        public Double itemprice { get; set; }

        // Values are stored in inches (as per `inventorymaster`).
        // We map `inventorymaster.itemlength` -> X width, `inventorymaster.itemwidth` -> Y depth.
        public long widthInches { get; set; }
        public long depthInches { get; set; }
    }

    public class stalldesignViewModel : stallbookinglist
    {
        // Room size in inches (from `stallbooking` -> `stallmaster`).
        public long roomWidthInches { get; set; }
        public long roomDepthInches { get; set; }

        // Grid size in inches (user configurable in UI).
        public long gridInches { get; set; } = 1;

        public List<roomdesigninventoryitemDTO> inventoryItems { get; set; } = new List<roomdesigninventoryitemDTO>();

        // Serialized JSON layout payload persisted in SQL.
        public string jsonLayout { get; set; }
    }
}

