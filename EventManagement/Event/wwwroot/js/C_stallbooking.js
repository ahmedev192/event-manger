

var fileData = new FormData();

onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/stallbooking/List"; }, 1000);
};

onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};

function onbtncancel() {


    var eventid = $("#eventid").dxSelectBox('instance').option('value');
    var openfrom = $("#openfrom").val();

    if (openfrom == "dashboard") {
        window.location.href = "/EventDashboard/Index/" + eventid;
    }
    else {
        window.location.href = "/stallbooking/List";
    }
}

$(document).ready(function () {


    var eventid = $("#eventid").dxSelectBox('instance').option('value');
    fillstalldata(eventid);

    const now = new Date();
    if ($("#bookingid").val() === "00000000-0000-0000-0000-000000000000") {
        $("#bookingdate").dxDateBox({
            value: now
        });

        debugger;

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

    var eventid = $("#eventid").dxSelectBox('instance').option('value');
    var openfrom = $("#openfrom").val();

    debugger;

    var obj = {

        bookingid: $("#bookingid").val(),

        bookingdate: moment($("#bookingdate").dxDateBox('instance').option('value')).format('YYYY-MM-DD'),

        clientid: $("#clientid").dxSelectBox('instance').option('value'),
        eventid: $("#eventid").dxSelectBox('instance').option('value'),
        sectiontype: $("#sectiontype").dxSelectBox('instance').option('value'),
        stallid: $("#stallid").val(),
        bookingamt: $("#bookingamt").dxTextBox('instance').option('value'),


    };

    debugger;

    $("#btnsubmit").prop('disabled', true);

    $.post('/stallbooking/Index', obj, function (result) {
        toastr.success(result);
        setTimeout(function () {
            if (openfrom == "dashboard") {
                window.location.href = "/EventDashboard/Index/" + eventid;
            }
            else {
                location.href = "/stallbooking/List";
            }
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



function onEventChage(data) {

    debugger;

    if (data.value != undefined && data.value != '' && data.value != '00000000-0000-0000-0000-000000000000') {
        fillstalldata(data.value);
    }
}


function fillstalldata(eventid) {

    debugger;

    var bookingid = $("#bookingid").val();

    debugger;

    $.ajax({
        url: "/CenCommon/GetStallByEvent",
        data: { eventid: eventid, bookingid: bookingid },
        success: function (Data) {


            debugger;

            var options = '';
            slctbox = document.getElementById('stallid');
            for (var i = 0; i < Data.length; i++) {
                var label = Data[i]['stallid'];
                var model = Data[i]['stallno']; //or whatever the value you want to show
                var opt = document.createElement('option');
                slctbox.options.add(new Option(model, label));
            }

        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })

}


function StallOnChange() {

    var stallid = $("#stallid").val();

    debugger;

    $.ajax({
        url: "/CenCommon/GetStallById",
        data: { stallid: stallid },
        success: function (Data) {


            debugger;

            document.getElementById('lblsection').innerHTML = Data.sectionname ;
            document.getElementById('lblstallsize').innerHTML = Data.stallsize ;
            document.getElementById('lblstalllayout').innerHTML = Data.stalllayout;

            onTypeChage();

            debugger;

        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })

}


function onTypeChage() {

    var stallid = $("#stallid").val();
    var sectiontype = $("#sectiontype").dxSelectBox('instance').option('value');

    debugger;

    $.ajax({
        url: "/CenCommon/GetStallCharges",
        data: { stallid: stallid, sectiontype: sectiontype },
        success: function (Data) {


            debugger;

            //stallcharges
            $("#bookingamt").dxTextBox('instance').option('value', Data.stallcharges);

            //document.getElementById('lblstalldtl').innerHTML = 'Section : ' + Data.sectionname + 'Stall Size : ' + Data.stallsize + 'Stall Layout : ' + Data.stalllayout;

            debugger;

        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })

}