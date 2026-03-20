var roleidval;
function onCheckChange(modname) {

    debugger;

    $(".chkAllAdd_" + modname).change(function () {
        $(".chkAdd_" + modname).prop('checked', $(this).prop('checked'));
    });

    $(".chkAllEdit_" + modname).change(function () {
        $(".chkEdit_" + modname).prop('checked', $(this).prop('checked'));
    });


    $(".chkAllDelete_" + modname).change(function () {
        $(".chkDelete_" + modname).prop('checked', $(this).prop('checked'));
    });


    $(".chkAllPrint_" + modname).change(function () {
        $(".chkPrint_" + modname).prop('checked', $(this).prop('checked'));
    });

    $(".chkAllExport_" + modname).change(function () {
        $(".chkExport_" + modname).prop('checked', $(this).prop('checked'));
    });

    $(".chkAllView_" + modname).change(function () {
        $(".chkView_" + modname).prop('checked', $(this).prop('checked'));
    });

    $(".chkAll_" + modname).change(function () {
        $(".chkAdd_" + modname).prop('checked', $(this).prop('checked'));
        $(".chkEdit_" + modname).prop('checked', $(this).prop('checked'));
        $(".chkDelete_" + modname).prop('checked', $(this).prop('checked'));
        $(".chkPrint_" + modname).prop('checked', $(this).prop('checked'));
        $(".chkExport_" + modname).prop('checked', $(this).prop('checked'));
        $(".chkView_" + modname).prop('checked', $(this).prop('checked'));
    });
}

function onRoleChage(data) {
    debugger;
    if (data.value != undefined && data.value != '' && data.value != '0') {
        roleidval = data.value;
        $.ajax({
            url: "/CenRights/RightsPartial",
            data: { roleid: data.value },
            success: function (Data) {
                $('#partialView').html(Data);
            },
            error: function (Data) {
                if (Data.responseText != '""') {
                    toastr.error(Data.responseText);
                }
            }
        })
    }
}

function onbtncancel() {
    window.location.href = "/CenRights/Index";
}

$("#btnsubmit").click(function (e) {

    debugger;

    /*alert($("#roleid").dxSelectBox("option", "value"));*/
    //var roleid_instance=$("#roleid").dxSelectBox("instance")
    //alert(roleid_instance.option("value"));
    var userRights = new Array();
    var i = 0;
    var mainModCount = $('#mainmodcnt').val();

    debugger;

    //console.log(mainModCount);
    for (i = 0; i < mainModCount; i++) {
        var moduleName = $('#Module_' + i).val();

        debugger;

        var j = 0;
        for (j = 0; j < $('#tbl_' + moduleName + i + ' tbody tr.actualrow').length; j++) {
            var item = {};

            var modname = moduleName + j;
            var formname = $("#name_" + modname).val();

            item.urightsid = $("#rightsid_" + moduleName + j).val();
            item.groupid = roleidval;
            item.modulename = formname;
            item.rightsid = $("#" + modname).val();
            item.addrights = $("#Add_" + moduleName + j).prop('checked');
            item.editrights = $("#Edit_" + moduleName + j).prop('checked');
            item.deleterights = $("#Delete_" + moduleName + j).prop('checked');
            item.printrights = $("#Print_" + moduleName + j).prop('checked');
            item.exportrights = $("#Export_" + moduleName + j).prop('checked');
            item.viewrights = $("#View_" + moduleName + j).prop('checked');

            debugger;

            userRights.push(item);
        }
    }

    debugger;

    var dataobject = {};
    dataobject.dTO1 = userRights;
    console.log(userRights);
    $.ajax({
        url: "/CenRights/Index",
        type: "POST",
        dataType: 'json',
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        data: dataobject,
        beforeSend: function () {
            $("#btnsubmit").prop('disabled', true); // disable button
        },
        success: function (Data) {
            toastr.success('Data saved successfully');
            setTimeout(function () { location.href = "/CenRights/Index"; }, 1000);
        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
            $("#btnsubmit").prop('disabled', false); // 
        }
    })

});
