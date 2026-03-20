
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
        url: "/inventorymaster/checkRights",
        type: 'GET',
        dataType: 'json',
        success: function (Data) {

            debugger;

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

    debugger;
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
            { "bSortable": false, "targets": 9 },
            { "targets": 9, "width": "15px" },
            { "className": "dt-center", "targets": [9] },
            { "bSortable": false, "targets": 10 },
            { "targets": 10, "width": "15px" },
            { "className": "dt-center", "targets": [10] },
        ],
        buttons: [
            {
                extend: 'excel',
                footer: true,
                "className": 'ml-2',
                title: 'Inventory Master',
            },
            {
                extend: 'csv',
                footer: true,
                title: 'Inventory Master',
            },
            {
                extend: 'pdf',
                title: 'Inventory Master',
                footer: true,
            },
            {
                extend: 'copy',
                footer: true,
                title: 'Inventory Master',
            },
            {
                extend: 'print',
                footer: true,
                title: 'Inventory Master',
            }
        ]

    });

    HideShowAccordingToUserRights();
}

function OnEdit(id) {
    // debugger;
    window.location = "/inventorymaster/Index/" + id;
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
                url: '/inventorymaster/DeleteData',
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
                            window.location = "/inventorymaster/List/";
                        }
                    })
                },
                error: function (Data) {
                    debugger;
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

