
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
        url: "/zonemanagermaster/checkRights",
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
    if (canEdit === false) {
        $('#datatable').DataTable().column('#colEdit').visible(false);
    }
    if (canDelete === false) {
        $('#datatable').DataTable().column('#colDelete').visible(false);
    }
}

function BindDataTable() {
    $('#datatable').DataTable({
        "lengthMenu": [[50, 100, 150, -1], [50, 100, 150, "All"]],
        "pageLength": 50,
        dom: 'lBfrtip',
        "columnDefs": [
            { "visible": false, "targets": 0 },
            { "bSortable": false, "targets": 5 },
            { "targets": 5, "width": "15px" },
            { "className": "dt-center", "targets": [5] },
            { "bSortable": false, "targets": 6 },
            { "targets": 6, "width": "15px" },
            { "className": "dt-center", "targets": [6] },
        ],
        buttons: [
            {
                extend: 'excel',
                footer: true,
                "className": 'ml-2',
                title: 'Zone Manager Master',
                exportOptions: {
                    columns: [1, 2, 3]
                }
            },
            {
                extend: 'csv',
                footer: true,
                title: 'Zone Manager Master',
                exportOptions: {
                    columns: [1, 2, 3]
                }
            },
            {
                extend: 'pdf',
                title: 'Zone Manager Master',
                footer: true,
                exportOptions: {
                    columns: [1, 2, 3]
                }
            },
            {
                extend: 'copy',
                footer: true,
                title: 'Zone Manager Master',
                exportOptions: {
                    columns: [1, 2, 3]
                }
            },
            {
                extend: 'print',
                footer: true,
                title: 'Zone Manager Master',
                exportOptions: {
                    columns: [1, 2, 3]
                }
            }
        ]

    });

    // HideShowAccordingToUserRights();
}

function OnEdit(id) {
    // debugger;
    window.location = "/zonemanagermaster/Index/" + id;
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
                url: '/zonemanagermaster/DeleteData',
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
                            window.location = "/zonemanagermaster/List/";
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

