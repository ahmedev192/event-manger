


var fileData = new FormData();

onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/receiptentry/List"; }, 1000);
};

onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};

function onbtncancel() {
    window.location.href = "/receiptentry/List";
}

$(document).ready(function () {


    const now = new Date();
    if ($("#receiptid").val() === "00000000-0000-0000-0000-000000000000") {

        $("#receiptdate").dxDateBox({
            value: now
        });
        
        $("#receipttime").dxDateBox({
            value: now
        });

        debugger;

        $("#transactiondate").dxDateBox({
            value: now
        });

        $("#divtransaction").hide();

    }
    else {

        onpaymentmodechange();

        $("#btnSelectPatient").dxButton("instance").option("disabled", true);

        var bookingid_1 = $("#bookingid").val();

        $.ajax({
            url: "/CenCommon/GetBookingDetail",
            data: { bookingid: bookingid_1 },
            success: function (Data) {
                fillbookingdetail(Data);
            },
            error: function (Data) {
                if (Data.responseText != '""') {
                    toastr.error(Data.responseText);
                }
            }
        })


    }

    //var filepath = $("#stallimagepath").val()
    //$('#image_preview').attr('src', filepath);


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

$("#btnsubmit").click(function (e) {
    savedata();
});

function savedata() {

    debugger;

    $("#frm").valid();

    debugger;

    var obj = {

        receiptid: $("#receiptid").val(),

        receiptdate: moment($("#receiptdate").dxDateBox('instance').option('value')).format('YYYY-MM-DD'),
        receipttime: moment($("#receipttime").dxDateBox('instance').option('value')).format('HH:mm'),

        //clientid: $("#clientid").dxSelectBox('instance').option('value'),
        //eventid: $("#eventid").dxSelectBox('instance').option('value'),

        bookingid: $("#bookingid").val(),
        clientid: $("#clientid").val(),
        eventid: $("#eventid").val(),
        stallid: $("#stallid").val(),

        receiptamt: $("#receiptamt").dxTextBox('instance').option('value'),
        
        paymentmode: $("#paymentmode").dxSelectBox('instance').option('value'),
        transacitonno: $("#transacitonno").dxTextBox('instance').option('value'),
        transactiondate: moment($("#transactiondate").dxDateBox('instance').option('value')).format('YYYY-MM-DD'),
        bankname: $("#bankname").dxTextBox('instance').option('value'),
        
        remarks: $("#remarks").dxTextArea('instance').option('value'),

    };

    debugger;

    $("#btnsubmit").prop('disabled', true);

    $.post('/receiptentry/Index', obj, function (result) {
        toastr.success(result);
        setTimeout(function () {
            location.href = "/receiptentry/List";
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

function showClientPopup(data) {

    debugger;

    const popup = $("#patient-popup").dxPopup("instance");
    popup.option({
        contentTemplate: $("#patient-template"),
    });
    popup.show();
    BindAllPatientDetailDataTable();

}

function BindAllPatientDetailDataTable() {

    debugger;

    $("#patientdatatable").dataTable().fnDestroy();
    var asInitVals = new Array();
    var oTable = $('#patientdatatable').DataTable({
        columns: [
            { 'data': 'bookingid' },
            {
                'data': 'bookingid',
                render: function (data, type, row) {
                    return '<input type="checkbox" class="patientcall-checkbox" style="zoom:1.5" value=' + row.bookingid + '>';
                }
            },
            { 'data': 'bookingdt', },
            { 'data': 'bookingcode', },
            { 'data': 'clientname', },
            { 'data': 'eventname' },
            { 'data': 'bookingamt' },
            { 'data': 'receiptamt' },
            { 'data': 'pendamt' },
            { 'data': 'bookingdate' },
        ],
        "columnDefs": [
            { "visible": false, "targets": 0 },
            { "visible": false, "targets": 9 },
            { "width": "0%", "targets": 0 },
        ],
        //bServerSide: true,
        "order": [[9, "desc"]],
        "ajax": {
            "url": "/CenCommon/GetAllPendRecList",
            "type": "GET",
        },
        "pageLength": 6,
        "bPaginate": true,
        "bLengthChange": false,
        "bFilter": true,
        "bInfo": false,
        "bAutoWidth": false
    });
}

function hidePatientPopupInfo(data) {
     debugger;
    const popup = $("#patient-popup").dxPopup("instance");
    var oTable = $('#patientdatatable').dataTable();
    var matches = [];
    var rowcollection = oTable.$(".patientcall-checkbox:checked", { "page": "all" });
    rowcollection.each(function (index, elem) {
        matches.push($(elem).val());
    });
    //console.log(matches);
    if (matches.length == 1) {
        if (matches.toString() != '' || matches.toString() != undefined)

            debugger;

            $.ajax({
                url: "/CenCommon/GetBookingDetail",
                data: { bookingid: matches.toString() },
                success: function (Data) {
                    fillbookingdetail(Data);
                },
                error: function (Data) {
                    if (Data.responseText != '""') {
                        toastr.error(Data.responseText);
                    }
                }
            })
        popup.hide();
    }
    else {
        alert("Please Select Only One Entry");
        return;
    }
}

function fillbookingdetail(pat) {

    $("#bookingid").val(pat.bookingid);
    $("#clientid").val(pat.clientid);
    $("#eventid").val(pat.eventid);
    $("#stallid").val(pat.stallid);

    $("#bookingcode").dxTextBox('instance').option('value', pat.bookingcode);
    $("#clientname").dxTextBox('instance').option('value', pat.clientname);
    $("#contactperson").dxTextBox('instance').option('value', pat.contactperson);
    $("#cityname").dxTextBox('instance').option('value', pat.cityname);
    
    $("#eventname").dxTextBox('instance').option('value', pat.eventname);
    $("#hallno").dxTextBox('instance').option('value', pat.hallno);
    $("#sectionname").dxTextBox('instance').option('value', pat.sectionname);
    $("#stallno").dxTextBox('instance').option('value', pat.stallno);
    
    $("#bookingamt").dxTextBox('instance').option('value', pat.bookingamt);
    $("#pendamt").dxTextBox('instance').option('value', pat.pendamt);

    if ($("#receiptid").val() != "00000000-0000-0000-0000-000000000000") {

        debugger;

        var bookingamt = $("#pendamt").dxTextBox('instance').option('value');
        var receiptamt = $("#receiptamt").dxTextBox('instance').option('value');

        debugger;

        var pendamt = bookingamt + receiptamt;
        $("#pendamt").dxTextBox('instance').option('value', pendamt);

        debugger;

    }

}

function onpaymentmodechange() {

    debugger;

    var paymentmode = $("#paymentmode").dxSelectBox('instance').option('value');

    debugger;

    if (paymentmode == "Cash Payment") {
        $("#divtransaction").hide();
    }
    else if (paymentmode == "") {
        $("#divtransaction").hide();
    }
    else if (paymentmode == null) {
        $("#divtransaction").hide();
    }
    else {
        $("#divtransaction").show();
    }

}
