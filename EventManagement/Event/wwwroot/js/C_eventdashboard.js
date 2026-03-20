
// Next ID for adding a new item
var _nextId = 1;

// ID of Product currently editing
var _activeId = 0;

function onbtnclear() {
    window.location.href = "/EventDashboard/Index";
}

$(document).ready(function () {

    if ($("#eventid").dxSelectBox('instance').option('value') != "00000000-0000-0000-0000-000000000000") {
        BindEventData();
    }

});


function BindEventData() {

    debugger;

    var eventid = $("#eventid").dxSelectBox('instance').option('value');

    debugger;

    $.ajax({
        url: "/EventDashboard/GetEventDetails",
        type: 'GET',
        "data": { eventid: eventid },
        dataType: 'json',
        success: function (Data) {

            debugger;

            filleventdetails(Data);

            debugger;

        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })
}

function filleventdetails(model) {

    debugger;

    var eventdtl = "";
    eventdtl = 'Address : ' + model.eventaddr + ', ' + model.cityname + ', ' + model.statename + ', ' + model.countryname + '<br />' + '<br />' + '&nbsp;';
    eventdtl += 'Event Date : ' + model.eventdate + ' - ' + model.eventtime + '<br />' + '<br />' + '&nbsp;';
    eventdtl += 'Timezone : ' + model.eventtimezone + '<br />' + '<br />' + '&nbsp;';

    debugger;

    document.getElementById('lbleventname').innerHTML = model.eventtype + ' - ' + model.eventname + '/' + model.eventcode + '<br />' + model.eventshname;
    document.getElementById('lbleventaddr').innerHTML = eventdtl;
    document.getElementById('lbltotstall').innerHTML = 'No of Booths: ' + model.totalstall;
    document.getElementById('lbltothall').innerHTML = 'No of Hall: ' + model.totalhall;
    document.getElementById('lblstallbook').innerHTML = 'No of Booked Booths: ' + model.totalbooking;
    document.getElementById('lblstallavail').innerHTML = 'No of Available Booths: ' + model.totalavail;

    debugger;

    document.getElementById('lblbookamt').innerHTML = 'Booking Amount : ' + model.bookingamt;
    document.getElementById('lblrecamt').innerHTML = 'Received Amount : ' + model.recamt;
    document.getElementById('lblpendamt').innerHTML = 'Pending Amount : ' + model.pendamt;

    debugger;

    var cnt = $('#ItemDatatable tr').length;

    $.each(model.halldtl, function (i, inv) {

        var RowHtml = '<tr id="tr_' + _nextId + '">';

        RowHtml = RowHtml + '<td style="display:none">' + inv.dtlid + '</td>'
        RowHtml = RowHtml + '<td style="display:none">' + inv.hallid + '</td>'
        RowHtml = RowHtml + '<td style="display:none">' + inv.zonemanagerid + '</td>'
        RowHtml = RowHtml + '<td>' + inv.hallno + '</td>'
        RowHtml = RowHtml + '<td>' + inv.zonename + '</td>'
        RowHtml = RowHtml + '<td>' + inv.zonearea + '</td>'
        RowHtml = RowHtml + '<td>' + inv.zonemanager + '</td>'

        RowHtml = RowHtml + '</tr> ';

        $('#ItemDatatable').append(RowHtml);
        _nextId += 1;
    });

    debugger;

    var cnt = $('#SItemDatatable tr').length;

    $.each(model.stalldtl, function (i, inv) {

        var RowHtml1 = '<tr id="tr_' + _nextId + '">';

        RowHtml1 = RowHtml1 + '<td style="display:none">' + inv.dtlid + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.stallno + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.hallno + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.sectionname + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.stallsize + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.stalllayout + '</td>'

        RowHtml1 = RowHtml1 + '</tr> ';

        $('#SItemDatatable').append(RowHtml1);
        _nextId += 1;
    });

    debugger;
    
    var cnt = $('#BItemDatatable tr').length;

    $.each(model.bookdtl, function (i, inv) {

        var quote_str = "'" + inv.bookingid + "'";

        var RowHtml1 = '<tr id="tr_' + _nextId + '">';

        RowHtml1 = RowHtml1 + '<td style="display:none">' + inv.bookingid + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.bookingcode + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.bookingdt + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.clientname + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.contactperson + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.cityname + '</br>' + '(' + inv.statename + ')' + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.hallno + '</br>'+ '(' + inv.sectionname + ')' + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.stallno + '</br>'+ '(' + inv.area +')' + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.bookingamt + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.receiptamt + '</td>'
        RowHtml1 = RowHtml1 + '<td>' + inv.pendamt + '</td>'
        RowHtml1 = RowHtml1 + '<td><i class="far fa-eye" style="font-size:20px;cursor:pointer;color:green" title="Stall Design" onclick="stalldesign(' + quote_str + ')" ></i></td>'

        RowHtml1 = RowHtml1 + '</tr> ';

        $('#BItemDatatable').append(RowHtml1);
        _nextId += 1;
    });

    debugger;



    debugger;

    BindDataTable();

}

function BindDataTable() {

    $('#SItemDatatable').DataTable({
        "lengthMenu": [[10, 50, 100, 150, -1], [10, 50, 100, 150, "All"]],
        "pageLength": 10,
        dom: 'lBfrtip',
        "columnDefs": [
            { "visible": false, "targets": 0 },
        ],
        "order": [[1, "asc"]],
    });

    $('#ItemDatatable').DataTable({
        "lengthMenu": [[10, 50, 100, 150, -1], [10, 50, 100, 150, "All"]],
        "pageLength": 10,
        dom: 'lBfrtip',
        "columnDefs": [
            { "visible": false, "targets": 0 },
        ],
        "order": [[3, "asc"]],
    });
    
    $('#BItemDatatable').DataTable({
        "lengthMenu": [[10, 50, 100, 150, -1], [10, 50, 100, 150, "All"]],
        "pageLength": 10,
        dom: 'lBfrtip',
        "columnDefs": [
            { "visible": false, "targets": 0 },
            { "bSortable": false, "targets": 11 },

            { "className": "dt-right", "targets": [8] },
            { "className": "dt-right", "targets": [9] },
            { "className": "dt-right", "targets": [10] },
            { "className": "dt-center", "targets": [11] },
        ],
        "order": [[1, "asc"]],

    });

}

function onbtnnewstall() {

    var eventid = $("#eventid").dxSelectBox('instance').option('value');
    if ($("#eventid").dxSelectBox("option", "value") == null || $("#eventid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Event");
        return false;
    }
    else {
        window.location = "/stallmaster/Index?eventid=" + eventid + "&openfrom=dashboard";
    }
}


function onbtnnewstallbook() {
    var eventid = $("#eventid").dxSelectBox('instance').option('value');
    if ($("#eventid").dxSelectBox("option", "value") == null || $("#eventid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Event");
        return false;
    }
    else {
        window.location = "/stallbooking/Index?eventid=" + eventid + "&openfrom=dashboard";
    }
}

function stalldesign(id) {
    debugger;
    window.location = "/stalldesign/Index/" + id;
}
