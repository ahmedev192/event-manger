onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/agencymaster/List"; }, 1000);
};
onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};
function onbtncancel() {
    window.location.href = "/agencymaster/List";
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
