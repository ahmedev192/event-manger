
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
        url: "/stallbooking/checkRights",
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
            { 'data': 'bookingid' },
            { 'data': 'bookingcode', },
            { 'data': 'bookingdt' },
            { 'data': 'clientname' },
            { 'data': 'contactperson' },
            {
                'data': 'cityname',
                render: function (data, type, row) {
                    returnstr = row.cityname + '</br>' + ' ( ' + row.statename + ')';
                    return returnstr;
                }
            },
            { 'data': 'eventname' },
            {
                'data': 'hallno',
                render: function (data, type, row) {
                    returnstr = row.hallno + '</br>' + ' ( ' + row.sectionname + ')';
                    return returnstr;
                }
            },
            {
                'data': 'stallno',
                render: function (data, type, row) {
                    returnstr = row.stallno + '</br>' + ' ( ' + row.area + ')';
                    return returnstr;
                }
            },
            { 'data': 'bookingamt' },
            { 'data': 'receiptamt' },
            { 'data': 'pendamt' },
            {
                'data': 'bookingid',
                render: function (data, type, row) {

                    debugger;

                    var quote_str = "'" + row.bookingid + "'";
                    var quote_str1 = row.bookingid;

                    var returnstr = "";

                    if (canEdit == true) {
                        returnstr = returnstr + '<i class="fa fa-edit"  style="font-size:15px;cursor:pointer;color:green" title="Edit Entry" onclick="OnEdit(' + quote_str + ')"></i>&nbsp;&nbsp;';
                    }
                    if (canDelete == true) {
                        returnstr = returnstr + '<i class="fas fa-trash-alt"  style="font-size:15px;cursor:pointer;color:red" title="Delete Entry" onclick="OnDelete(' + quote_str + ')"></i>&nbsp;&nbsp;';
                    }
                    if (canPrint == true) {
                        returnstr = returnstr + '<a style="cursor:pointer;" target="blank" href="/stallbooking/RepPrint?id=' + quote_str1 + '"><i class="fas fa-print" style="cursor:pointer;font-size:15px;color:green" title="Bill Print" ></i></a> &nbsp;&nbsp; ';
                    }

                    //var patid_str = '0';
                    //var ordercode_str = "'" + row.bookingcode + "'";
                    //var patname_str = "'" + row.patname + "'";
                    //var patmobileno_str = "'" + row.mobileno + "'";

                    //debugger;

                    //returnstr = returnstr + '<i class="fa fa-whatsapp"  aria-hidden="true" style="font-size:15px;color:green;cursor:pointer" title="Send WhatsApp" onclick="ShowMsgPopup(' + quote_str1 + ', ' + ordercode_str + ', ' + patid_str + ', ' + patname_str + ', ' + patmobileno_str + ')"></i>&nbsp;&nbsp;';

                    debugger;

                    return returnstr;
                }
            },


        ],

        "columnDefs": [

            { "bSortable": false, "targets": 12 },
            { "visible": false, "targets": 0 },

            { "className": "dt-right", "targets": [9] },
            { "className": "dt-right", "targets": [10] },
            { "className": "dt-right", "targets": [11] },

            { "className": "dt-center", "targets": [12] },

            { "targets": 12, "width": "100px" },

        ],
        dom: 'lBfrtip',
        buttons: [
            {
                extend: 'excelHtml5',
                title: 'Stall Booking'
            },
            {
                extend: 'csvHtml5',
                title: 'Stall Booking'
            },
            {
                extend: 'pdfHtml5',
                title: 'Stall Booking',
                pageSize: 'LEGAL'
            },
            {
                extend: 'copyHtml5',
                title: 'Stall Booking'
            },
            {
                extend: 'print',
                title: 'Stall Booking'
            }
        ],
        "order": [[2, "desc"]],
        "ajax": {
            "url": "/stallbooking/GetRecordList",
            "type": "GET",
            "data": { FromDate: FromDate, ToDate: ToDate },
        },
    });

}

function OnEdit(id) {
    // debugger;
    window.location = "/stallbooking/Index/" + id;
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
                url: '/stallbooking/DeleteData',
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
                            window.location = "/stallbooking/List/";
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

