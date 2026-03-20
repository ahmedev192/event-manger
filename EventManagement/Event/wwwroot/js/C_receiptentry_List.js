
var canAdd = false;
var canEdit = false;
var canDelete = false;
var canPrint = false;
var canExport = false;
var canView = false;

$(document).ready(function () {

    var now = new Date();
    var month = (now.getMonth() + 1);
    var day = now.getDate();
    if (month < 10)
        month = "0" + month;
    if (day < 10)
        day = "0" + day;
    var output = now.getFullYear() + '-' + month + '-' + day;


    $('#txtFromDate').val(output);
    $('#txtToDate').val(output);

    BindUserRights();
    //BindDataTable();
});

function BindUserRights() {
    $.ajax({
        url: "/receiptentry/checkRights",
        type: 'GET',
        dataType: 'json',
        success: function (Data) {
            canAdd = Data.addrights;
            canEdit = Data.editrights;
            canDelete = Data.deleterights;
            canPrint = Data.printrights;
            canExport = Data.exportrights;
            canView = Data.viewrights;

            SearchData();
        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })
}

function SearchData() {

    debugger;

    var FromDate = $('#txtFromDate').val();
    var ToDate = $('#txtToDate').val();

    var str = "";
    if ($.fn.DataTable.isDataTable("#datatable")) {
        $('#datatable').DataTable().clear().destroy();
    }

    debugger;

    var oTable = $('#datatable').DataTable({
        'iDisplayLength': 50,
        columns: [
            { 'data': 'receiptid' },
            { 'data': 'receiptcode', },
            { 'data': 'receiptdt' },
            { 'data': 'clientname' },
            {
                'data': 'cityname',
                render: function (data, type, row) {
                    returnstr = row.cityname + '</br>' + ' ( ' + row.statename + ')';
                    return returnstr;
                }
            },
            {
                'data': 'eventname',
                render: function (data, type, row) {
                    returnstr = row.eventname + '</br>' + row.hallno + ' -- ' + ' ( ' + row.sectionname + ')';
                    return returnstr;
                }
            },
            { 'data': 'stallno' },
            { 'data': 'receiptamt' },
            { 'data': 'paymentmode' },
            {
                'data': 'receiptid',
                render: function (data, type, row) {

                    debugger;

                    var quote_str = "'" + row.receiptid + "'";
                    var quote_str1 = row.receiptid;

                    var returnstr = "";

                    if (canEdit == true) {
                        returnstr = returnstr + '<i class="fa fa-edit"  style="font-size:15px;cursor:pointer;color:green" title="Edit Entry" onclick="OnEdit(' + quote_str + ')"></i>&nbsp;&nbsp;';
                    }
                    if (canDelete == true) {
                        returnstr = returnstr + '<i class="fas fa-trash-alt"  style="font-size:15px;cursor:pointer;color:red" title="Delete Entry" onclick="OnDelete(' + quote_str + ')"></i>&nbsp;&nbsp;';
                    }
                    if (canPrint == true) {
                        returnstr = returnstr + '<a style="cursor:pointer;" target="blank" href="/receiptentry/RepPrint?id=' + quote_str1 + '"><i class="fas fa-print" style="cursor:pointer;font-size:15px;color:green" title="Receipt Print" ></i></a> &nbsp;&nbsp; ';
                    }

                    debugger;

                    return returnstr;
                }
            },


        ],

        "columnDefs": [

            { "bSortable": false, "targets": 9 },

            { "visible": false, "targets": 0 },

            { "className": "dt-right", "targets": [7] },

            { "className": "dt-center", "targets": [9] },

            { "targets": 9, "width": "100px" },

        ],
        dom: 'lBfrtip',
        buttons: [
            {
                extend: 'excelHtml5',
                title: 'Receipt Entry'
            },
            {
                extend: 'csvHtml5',
                title: 'Receipt Entry'
            },
            {
                extend: 'pdfHtml5',
                title: 'Receipt Entry',
                pageSize: 'LEGAL'
            },
            {
                extend: 'copyHtml5',
                title: 'Receipt Entry'
            },
            {
                extend: 'print',
                title: 'Receipt Entry'
            }
        ],
        "order": [[2, "desc"]],
        "ajax": {
            "url": "/receiptentry/GetRecordList",
            "type": "GET",
            "data": { FromDate: FromDate, ToDate: ToDate },
        },
    });

}

function OnEdit(id) {
    // debugger;
    window.location = "/receiptentry/Index/" + id;
}

function OnDelete(id) {
    const swalWithBootstrapButtons = Swal.mixin({
        customClass: {
            confirmButton: 'btn btn-success',
            cancelButton: 'btn btn-danger mr-2'
        },
        buttonsStyling: false
    })
    swalWithBootstrapButtons.fire({
        title: 'Are you sure?',
        text: "You won't be able to revert this!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, delete it!',
        cancelButtonText: 'No, cancel!',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: 'POST',
                dataType: 'json',
                url: '/receiptentry/DeleteData',
                data: { id: id },
                success: function (Data) {
                    swalWithBootstrapButtons.fire({
                        title: "Deleted!",
                        text: "Record has been deleted.!",
                        type: "success",
                        confirmButtonText: "OK"
                    }).then((result) => {
                        if (result.isConfirmed) {
                            //BindDataTable();
                            window.location = "/receiptentry/List/";
                        }
                    })
                },
                error: function (Data) {
                    toastr.error(Data.responseText);
                }
            });
        }
        else if (result.dismiss === Swal.DismissReason.cancel) {
            swalWithBootstrapButtons.fire(
                'Cancelled',
                'Record Not Deleted',
                'error'
            )
        }
    })
}

