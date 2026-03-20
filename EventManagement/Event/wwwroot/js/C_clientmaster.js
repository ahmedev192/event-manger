
// Next ID for adding a new item
var _nextId = 1;

// ID of Product currently editing
var _activeId = 0;

var fileData = new FormData();

onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/clientmaster/List"; }, 1000);
};
onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};
function onbtncancel() {
    window.location.href = "/clientmaster/List";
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


    var filepath = $("#clientlogopath").val()
    $('#image_preview').attr('src', filepath);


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

function readfile(input) {

    debugger;

    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#image_preview').attr('src', e.target.result);
        }

        fileData.append("files", input.files[0]);
        reader.readAsDataURL(input.files[0]);
    }
}

$('#buttonRemove').click(function () {
    fileData.delete("files");
    $('#image_preview').attr('src', "");
});




$("#ItemDatatable").on("click", "#DeleteButton", function () {
    $(this).closest("tr").remove();
});


function AddChildData() {

    var Item = [];
    var ItemList = {};

    if ($("#categoryid").dxSelectBox("option", "value") == null || $("#categoryid").dxSelectBox("option", "value") == '00000000-0000-0000-0000-000000000000') {
        toastr.error("Please Select Category");
        return false;
    }
    else {
        var cnt = $('#ItemDatatable tr').length;
        ItemList.id = $("#dtlid").val();

        // debugger;

        ItemList.id = $("#dtlid").val();
        ItemList.categoryid = $("#categoryid").dxSelectBox("option", "value");
        ItemList.categoryname = $("#categoryid").dxSelectBox("option", "text");

        Item.push(ItemList);

        debugger;

        if ($("#btnadd").text() == "Update") {
            var row = $("#ItemDatatable button[data-id='" + _activeId + "']")
                .parents("tr")[0];

            $(row).after('<tr id="tr_' + _activeId + '">' +

                '<td style="display:none">' + ItemList.id + '</td>' +
                '<td style="display:none">' + ItemList.categoryid + '</td>' +
                '<td>' + ItemList.categoryname + '</td>' +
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
                RowHtml = RowHtml + '<td style="display:none">' + value.categoryid + '</td>'
                RowHtml = RowHtml + '<td>' + value.categoryname + '</td>'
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
    $("#categoryid").dxSelectBox("instance").option('value', '');
    $("#btnadd").text("ADD");

}

function ItemDisplay(ctl, cnt) {

    debugger;

    let now = new Date();
    var row = $(ctl).parents("tr");
    var cols = row.children("td");

    _activeId = $($(cols[3]).children("button")[0]).data("id");

    $("#dtlid").val($(cols[0]).text().trim());
    $("#categoryid").dxSelectBox("instance").option('value', $(cols[1]).text().trim());

    $("#btnadd").text("Update");
}


$("#btnsubmit").click(function (e) {
    savedata();
});

function savedata() {

    debugger;

    $("#frm").valid();

    var t = document.getElementById('ItemDatatable');
    var rowCount = $('#ItemDatatable tr').length;
    var i;

    debugger;
    var obj = {

        clientid: $("#clientid").val(),

        clientcode: $("#clientcode").dxTextBox('instance').option('value'),
        clientname: $("#clientname").dxTextBox('instance').option('value'),
        clientdescr: $("#clientdescr").dxTextArea('instance').option('value'),

        clientaddr: $("#clientaddr").dxTextArea('instance').option('value'),
        townname: $("#townname").dxTextBox('instance').option('value'),
        area: $("#area").dxTextBox('instance').option('value'),
        businesstypeid: $("#businesstypeid").dxSelectBox('instance').option('value'),
        cityid: $("#cityid").dxSelectBox('instance').option('value'),
        pincode: $("#pincode").dxTextBox('instance').option('value'),
        stateid: $("#stateid").dxSelectBox('instance').option('value'),
        countryid: $("#countryid").dxSelectBox('instance').option('value'),

        landlineno: $("#landlineno").dxTextBox('instance').option('value'),
        emailid: $("#emailid").dxTextBox('instance').option('value'),
        website: $("#website").dxTextBox('instance').option('value'),
        panno: $("#panno").dxTextBox('instance').option('value'),
        gstno: $("#gstno").dxTextBox('instance').option('value'),


        contactperson: $("#contactperson").dxTextBox('instance').option('value'),
        owneremail: $("#owneremail").dxTextBox('instance').option('value'),
        contactno: $("#contactno").dxTextBox('instance').option('value'),
        ownerwhatsapp: $("#ownerwhatsapp").dxCheckBox('instance').option('value'),

        executivename: $("#executivename").dxTextBox('instance').option('value'),
        executiveemail: $("#executiveemail").dxTextBox('instance').option('value'),
        executiveno: $("#executiveno").dxTextBox('instance').option('value'),
        executivewhatsapp: $("#executivewhatsapp").dxCheckBox('instance').option('value'),

        gowramember: $("#gowramember").dxSelectBox('instance').option('value'),
        gowramemberno: $("#gowramemberno").dxTextBox('instance').option('value'),


        detail: []
    };

    debugger;


    for (i = 1; i < rowCount; i++) {
        var item = {};

        item.dtlid = $(t.rows[i].cells[0]).text();
        item.categoryid = $(t.rows[i].cells[1]).text();

        obj.detail.push(item);
    }


    $("#btnsubmit").prop('disabled', true);

    fileData.append("id", $("#clientid").val());
    fileData.append("clientlogo", $("#clientlogo").val());


    $.post('/clientmaster/Index', obj, function (result) {

        $.ajax({
            url: "/clientmaster/SaveFileData",
            type: "POST",
            contentType: false,
            processData: false,
            data: fileData,
            success: function (Data) {
                toastr.success(Data);
                setTimeout(function () {
                    location.href = "/clientmaster/List";
                }, 1000);
            },
            error: function (Data) {
                if (Data.responseText != '""') {
                    toastr.error(Data.responseText);
                }
                $("#btnsubmit").show();
            }
        })

    })
        .fail(function (data) {
            if (data.responseJSON != '""') {
                toastr.error(data.responseJSON);
                $("#btnsubmit").prop('disabled', false);

            }
        });
    $("#btnsubmit").prop('disabled', false);


}

