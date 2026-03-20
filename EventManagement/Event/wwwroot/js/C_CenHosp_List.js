
var canAdd = false;
var canEdit = false;
var canDelete = false;
var canPrint = false;
var canExport = false;
var canView = false;

$(document).ready(function () {
     BindUserRights();
    //BindDataTable();
});

function BindUserRights() {
    $.ajax({
        url: "/CenHosp/checkRights",
        type: 'GET',
        dataType: 'json',
        success: function (Data) {
            canAdd = Data.addrights;
            canEdit = Data.editrights;
            canDelete = Data.deleterights;
            canPrint = Data.printrights;
            canExport = Data.exportrights;
            canView = Data.viewrights;

            BindDataTable();
        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
        }
    })
}

function HideShowAccordingToUserRights() {
    if (!canAdd)
        $('#btnNew').hide();
    if (canEdit === false ) {
        $('#datatable').DataTable().column('#colEditDelete').visible(false);
    }
}

function BindDataTable() {
    $('#datatable').DataTable({
        "lengthMenu": [[50, 100, 150, -1], [50, 100, 150, "All"]],
        "pageLength": 50,
        dom: 'lBfrtip',
        "columnDefs": [
            { "visible": false, "targets": 0 },
            { "bSortable": false, "targets": 9 },
            { "targets": 9, "width": "15px" },
            { "className": "dt-center", "targets": [9] },
        ],
        buttons: [
            {
                extend: 'excel',
                footer: true,
                "className": 'ml-2',
                title: 'Hospital Master',
            },
            {
                extend: 'csv',
                footer: true,
                title: 'Hospital Master',
            },
            {
                extend: 'pdf',
                title: 'Hospital Master',
                footer: true,
            },
            {
                extend: 'copy',
                footer: true,
                title: 'Hospital Master',
            },
            {
                extend: 'print',
                footer: true,
                title: 'Hospital Master',
            }
        ]

    });

     HideShowAccordingToUserRights();
}

function OnEdit(id) {
    window.location = "/CenHosp/Index/" + id;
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
                url: '/CenHosp/DeleteData',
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
                            window.location = "/CenHosp/List/";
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

