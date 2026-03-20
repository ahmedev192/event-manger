
// Next ID for adding a new item
var _nextId = 1;

// ID of Product currently editing
var _activeId = 0;

onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/eventmaster/List"; }, 1000);
};
onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};
function onbtncancel() {
    window.location.href = "/eventmaster/List";
}


$(document).ready(function () {

    debugger;

    const now = new Date();
    $("#totalstall").ForceNumericOnly();

    if ($("#eventid").val() === "00000000-0000-0000-0000-000000000000") {
        $("#eventstartdate").dxDateBox({
            value: now
        });

        $("#eventenddate").dxDateBox({
            value: now
        });

        $("#eventstarttime").dxDateBox({
            value: now
        });

        $("#eventendtime").dxDateBox({
            value: now
        });

        debugger;

    }
    else {
        debugger;

        if ($("#cityid").dxSelectBox("instance").option('value') != undefined && $("#cityid").dxSelectBox("instance").option('value') != '' && $("#cityid").dxSelectBox("instance").option('value') != '00000000-0000-0000-0000-000000000000')
            fillCountryState($("#cityid").dxSelectBox("instance").option('value'));
    }

});


jQuery.fn.ForceNumericOnly =
    function () {
        return this.each(function () {
            $(this).keydown(function (e) {
                var key = e.charCode || e.keyCode || 0;
                // allow backspace, tab, delete, enter, arrows, numbers and keypad numbers ONLY
                // home, end, period, and numpad decimal
                return (
                    key == 8 ||
                    key == 9 ||
                    key == 13 ||
                    key == 46 ||
                    key == 110 ||
                    key == 190 ||
                    (key >= 35 && key <= 40) ||
                    (key >= 48 && key <= 57) ||
                    (key >= 96 && key <= 105));
            });
        });
    };


jQuery.fn.ForceTextOnly =
    function () {
        return this.each(function () {
            $(this).keydown(function (e) {
                var key = e.charCode || e.keyCode || 0;
                // debugger;
                return ((key > 64 && key < 91) || key == 8 || key == 32);

            });
        });
    };


function onCityChage(data) {

    debugger;

    if (data.value != undefined && data.value != '' && data.value != '00000000-0000-0000-0000-000000000000') {
        fillCountryState(data.value);
    }
}


function fillCountryState(cityid) {
    $.ajax({
        url: "/CenCommon/GetStateByCity",
        data: { cityid: cityid },
        success: function (Data) {


            debugger;

            //Fill State selectbox
            var statedata = [{
                stateid: Data.stateid,
                statename: Data.statename
            }]
            $("#stateid").dxSelectBox({
                dataSource: statedata,
                valueExpr: "stateid",
                displayExpr: "statename"
            });
            $("#stateid").dxSelectBox("instance").option('value', Data.stateid);

            //Fill Country SelectBox
            var countrydata = [{
                countryid: Data.countryid,
                countryname: Data.countryname
            }]
            $("#countryid").dxSelectBox({
                dataSource: countrydata,
                valueExpr: "countryid",
                displayExpr: "countryname"
            });
            $("#countryid").dxSelectBox("instance").option('value', Data.countryid);
        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })

}

function AddChildData() {

    var Item = [];
    var ItemList = {};

    if ($("#hallid").dxSelectBox("option", "value") == null || $("#hallid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Hall");
        return false;
    }
    else if ($("#zonename").dxTextBox("option", "value") == null || $("#zonename").dxTextBox("option", "value") == '') {
        toastr.error("Please Enter Zone Name");
        return false;
    }
    else if ($("#zonearea").dxTextBox("option", "value") == null || $("#zonearea").dxTextBox("option", "value") == '') {
        toastr.error("Please Enter Zone Area");
        return false;
    }
    else if ($("#zonemanagerid").dxSelectBox("option", "value") == null || $("#zonemanagerid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Zone Manager");
        return false;
    }
    else {
        var cnt = $('#ItemDatatable tr').length;
        ItemList.id = $("#dtlid").val();

         debugger;

        ItemList.id = $("#dtlid").val();
        ItemList.hallid = $("#hallid").dxSelectBox("option", "value");
        ItemList.hallname = $("#hallid").dxSelectBox("option", "text");

        ItemList.zonename = $("#zonename").dxTextBox("option", "value");
        ItemList.zonearea = $("#zonearea").dxTextBox("option", "value");

        ItemList.zonemanagerid = $("#zonemanagerid").dxSelectBox("option", "value");
        ItemList.zonemanager = $("#zonemanagerid").dxSelectBox("option", "text");

        Item.push(ItemList);

        debugger;

        if ($("#btnadd").text() == "Update") {
            var row = $("#ItemDatatable button[data-id='" + _activeId + "']")
                .parents("tr")[0];

            $(row).after('<tr id="tr_' + _activeId + '">' +

                '<td style="display:none">' + ItemList.id + '</td>' +
                '<td style="display:none">' + ItemList.hallid + '</td>' +
                '<td style="display:none">' + ItemList.zonemanagerid + '</td>' +
                '<td>' + ItemList.hallname + '</td>' +
                '<td>' + ItemList.zonename + '</td>' +
                '<td>' + ItemList.zonearea + '</td>' +
                '<td>' + ItemList.zonemanager + '</td>' +
                '<td style="width:10px;"><button type="button" onclick="ItemDisplay(this,' + _activeId + ');" class="btn btn -default" data-id=' + _activeId + '><span class="fa fa-edit text-danger" /></button></td>' +
                '<td style="width:10px;"><button type="button" id="DeleteButton" class="btn btn -default"><span class="fa fa-trash text-danger" /></button></td></tr > ');
            // Remove original product
            $(row).remove();

        }
        else {

            var cnt = $('#ItemDatatable tr').length;

            $.each(Item, function (key, value) {

                var RowHtml = '<tr id="tr_' + _nextId + '">';

                RowHtml = RowHtml + '<td style="display:none">' + value.id + '</td>'
                RowHtml = RowHtml + '<td style="display:none">' + value.hallid + '</td>'
                RowHtml = RowHtml + '<td style="display:none">' + value.zonemanagerid + '</td>'
                RowHtml = RowHtml + '<td>' + value.hallname + '</td>'
                RowHtml = RowHtml + '<td>' + value.zonename + '</td>'
                RowHtml = RowHtml + '<td>' + value.zonearea + '</td>'
                RowHtml = RowHtml + '<td>' + value.zonemanager + '</td>'
                RowHtml = RowHtml + '<td style="width:10px;"><button type="button" onclick="ItemDisplay(this,' + _nextId + ');" class="btn btn -default" data-id=' + _nextId + '><span class="fa fa-edit text-danger" /></button></td> ';
                RowHtml = RowHtml + '<td style="width:10px;"><button type="button" id="DeleteButton" class="btn btn -default"><span class="fa fa-trash text-danger" /></button></td > ';

                RowHtml = RowHtml + '</tr> ';

                $('#ItemDatatable').append(RowHtml);
                _nextId += 1;

            })
        }
        clearchild();
    }
}

function clearchild() {

    $("#dtlid").val('0');
    $("#hallid").dxSelectBox("instance").option('value', '');
    $("#zonename").dxTextBox("instance").option('value', '');
    $("#zonearea").dxTextBox("instance").option('value', '');
    $("#zonemanagerid").dxSelectBox("instance").option('value', '');
    $("#btnadd").text("ADD");

}

function ItemDisplay(ctl, cnt) {

    debugger;

    let now = new Date();
    var row = $(ctl).parents("tr");
    var cols = row.children("td");

    _activeId = $($(cols[7]).children("button")[0]).data("id");

    $("#dtlid").val($(cols[0]).text().trim());
    $("#hallid").dxSelectBox("instance").option('value', $(cols[1]).text().trim());
    $("#zonemanagerid").dxSelectBox("instance").option('value', $(cols[2]).text().trim());
    $("#zonename").dxTextBox("instance").option('value', $(cols[4]).text().trim());
    $("#zonearea").dxTextBox("instance").option('value', $(cols[5]).text().trim());

    $("#btnadd").text("Update");
}

$("#ItemDatatable").on("click", "#DeleteButton", function () {
    $(this).closest("tr").remove();
});

function InvAddChildData() {

    var Item = [];
    var ItemList = {};

    if ($("#itemid").dxSelectBox("option", "value") == null || $("#itemid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Inventory Item");
        return false;
    }
    else if ($("#agencyid").dxSelectBox("option", "value") == null || $("#agencyid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Inventory Provider");
        return false;
    }
    else if ($("#itemprice").dxTextBox("option", "value") == null || $("#itemprice").dxTextBox("option", "value") == '') {
        toastr.error("Please Enter Item Price");
        return false;
    }
    else if ($("#availqty").dxTextBox("option", "value") == null || $("#availqty").dxTextBox("option", "value") == '') {
        toastr.error("Please Enter Available Qty");
        return false;
    }
    else {
        var cnt = $('#InvItemDatatable tr').length;
        ItemList.id = $("#dtlid").val();

        debugger;

        ItemList.id = $("#dtlid").val();
        ItemList.itemid = $("#itemid").dxSelectBox("option", "value");
        ItemList.itemname = $("#itemid").dxSelectBox("option", "text");

        ItemList.agencyid = $("#agencyid").dxSelectBox("option", "value");
        ItemList.agencyname = $("#agencyid").dxSelectBox("option", "text");

        ItemList.itemprice = $("#itemprice").dxTextBox("option", "value");
        ItemList.availqty = $("#availqty").dxTextBox("option", "value");

        Item.push(ItemList);

        debugger;

        if ($("#btninvadd").text() == "Update") {
            var row = $("#InvItemDatatable button[data-id='" + _activeId + "']")
                .parents("tr")[0];

            $(row).after('<tr id="tr_' + _activeId + '">' +

                '<td style="display:none">' + ItemList.id + '</td>' +
                '<td style="display:none">' + ItemList.itemid + '</td>' +
                '<td style="display:none">' + ItemList.agencyid + '</td>' +
                '<td>' + ItemList.itemname + '</td>' +
                '<td>' + ItemList.agencyname + '</td>' +
                '<td>' + ItemList.itemprice + '</td>' +
                '<td>' + ItemList.availqty + '</td>' +
                '<td style="width:10px;"><button type="button" onclick="InvItemDisplay(this,' + _activeId + ');" class="btn btn -default" data-id=' + _activeId + '><span class="fa fa-edit text-danger" /></button></td>' +
                '<td style="width:10px;"><button type="button" id="InvDeleteButton" class="btn btn -default"><span class="fa fa-trash text-danger" /></button></td></tr > ');
            // Remove original product
            $(row).remove();

        }
        else {

            var cnt = $('#InvItemDatatable tr').length;

            $.each(Item, function (key, value) {

                var RowHtml = '<tr id="tr_' + _nextId + '">';

                RowHtml = RowHtml + '<td style="display:none">' + value.id + '</td>'
                RowHtml = RowHtml + '<td style="display:none">' + value.itemid + '</td>'
                RowHtml = RowHtml + '<td style="display:none">' + value.agencyid + '</td>'
                RowHtml = RowHtml + '<td>' + value.itemname + '</td>'
                RowHtml = RowHtml + '<td>' + value.agencyname + '</td>'
                RowHtml = RowHtml + '<td>' + value.itemprice + '</td>'
                RowHtml = RowHtml + '<td>' + value.availqty + '</td>'
                RowHtml = RowHtml + '<td style="width:10px;"><button type="button" onclick="InvItemDisplay(this,' + _nextId + ');" class="btn btn -default" data-id=' + _nextId + '><span class="fa fa-edit text-danger" /></button></td> ';
                RowHtml = RowHtml + '<td style="width:10px;"><button type="button" id="InvDeleteButton" class="btn btn -default"><span class="fa fa-trash text-danger" /></button></td > ';

                RowHtml = RowHtml + '</tr> ';

                $('#InvItemDatatable').append(RowHtml);
                _nextId += 1;

            })
        }
        invclearchild();
    }
}

function invclearchild() {

    $("#dtlid").val('0');
    $("#itemid").dxSelectBox("instance").option('value', '');
    $("#agencyid").dxSelectBox("instance").option('value', '');
    $("#itemprice").dxTextBox("instance").option('value', '');
    $("#availqty").dxTextBox("instance").option('value', '');
    $("#btninvadd").text("ADD");

}

function InvItemDisplay(ctl, cnt) {

    debugger;

    let now = new Date();
    var row = $(ctl).parents("tr");
    var cols = row.children("td");

    _activeId = $($(cols[7]).children("button")[0]).data("id");

    $("#dtlid").val($(cols[0]).text().trim());
    $("#itemid").dxSelectBox("instance").option('value', $(cols[1]).text().trim());
    $("#agencyid").dxSelectBox("instance").option('value', $(cols[2]).text().trim());
    $("#itemprice").dxTextBox("instance").option('value', $(cols[5]).text().trim());
    $("#availqty").dxTextBox("instance").option('value', $(cols[6]).text().trim());

    $("#btninvadd").text("Update");
}

$("#InvItemDatatable").on("click", "#InvDeleteButton", function () {
    $(this).closest("tr").remove();
});

$("#btnsubmit").click(function (e) {
    savedata();
});

function savedata() {

    debugger;

    $("#frm").valid();

    var t = document.getElementById('ItemDatatable');
    var rowCount = $('#ItemDatatable tr').length;
    
    var t1 = document.getElementById('InvItemDatatable');
    var rowCount1 = $('#InvItemDatatable tr').length;

    var i;

    debugger;

    var obj = {

        eventid: $("#eventid").val(),

        eventcode: $("#eventcode").dxTextBox('instance').option('value'),
        eventtype: $("#eventtype").dxSelectBox('instance').option('value'),
        eventcategory: $("#eventcategory").dxSelectBox('instance').option('value'),
        eventshname: $("#eventshname").dxTextBox('instance').option('value'),
        eventname: $("#eventname").dxTextBox('instance').option('value'),

        eventstartdate: moment($("#eventstartdate").dxDateBox('instance').option('value')).format('YYYY-MM-DD'),
        eventenddate: moment($("#eventenddate").dxDateBox('instance').option('value')).format('YYYY-MM-DD'),
        eventstarttime: moment($("#eventstarttime").dxDateBox('instance').option('value')).format('HH:mm:ss'),
        eventendtime: moment($("#eventendtime").dxDateBox('instance').option('value')).format('HH:mm:ss'),

        eventtimezone: $("#eventtimezone").dxTextBox('instance').option('value'),
        address: $("#address").dxTextArea('instance').option('value'),
        cityid: $("#cityid").dxSelectBox('instance').option('value'),
        stateid: $("#stateid").dxSelectBox('instance').option('value'),
        countryid: $("#countryid").dxSelectBox('instance').option('value'),
        totalstall: $("#totalstall").dxTextBox('instance').option('value'),



        halldtl: [],
        invdtl: []
    };

    debugger;

    for (i = 1; i < rowCount; i++) {
        var item = {};

        item.dtlid = $(t.rows[i].cells[0]).text();
        item.hallid = $(t.rows[i].cells[1]).text();
        item.zonemanagerid = $(t.rows[i].cells[2]).text();
        item.zonename = $(t.rows[i].cells[4]).text();
        item.zonearea= $(t.rows[i].cells[5]).text();

        obj.halldtl.push(item);
    }

    debugger;

    for (i = 1; i < rowCount1; i++) {
        var item = {};

        item.dtlid = $(t1.rows[i].cells[0]).text();
        item.invid = $(t1.rows[i].cells[1]).text();
        item.agencyid = $(t1.rows[i].cells[2]).text();
        item.itemprice = $(t1.rows[i].cells[5]).text();
        item.noofqty = $(t1.rows[i].cells[6]).text();

        obj.invdtl.push(item);
    }

    debugger;

    $("#btnsubmit").prop('disabled', true);

    $.post('/eventmaster/Index', obj, function (result) {
        toastr.success(result);
        setTimeout(function () {
            location.href = "/eventmaster/List";
        }, 1000);
    })
        .fail(function (data) {
            if (data.responseJSON != '""') {
                toastr.error(data.responseJSON);
                $("#btnsubmit").prop('disabled', false);

            }
        });
    $("#btnsubmit").prop('disabled', false);


}
