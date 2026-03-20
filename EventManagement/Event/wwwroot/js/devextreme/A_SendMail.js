$("#btnAddPatient").click(function (e) {
    GetDataByType('patient');
});

$("#btnAddCenter").click(function (e) {
    GetDataByType('center');
});

$("#btnAddDoctor").click(function (e) {
    GetDataByType('lead');
});

$("#chkAll").click(function () {
    $(".chkclass").prop('checked', $(this).prop('checked'));
});



$(document).ready(function () {
    BindDataTable();
});
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "lengthMenu": [[50, 100, 150, -1], [50, 100, 150, "All"]],
        "pageLength": 50, 
        "ajax": {
            "url": "/"
        },
        "columns": [
            { "data": "id", "width": "20%" },
            { "data": "name", "width": "35%" },
            { "data": "email", "width": "15%" },

        ]
    });
}





 {
    $("#datatable").dataTable().fnDestroy();
    var asInitVals = new Array();
    var oTable = $('#datatable').DataTable({
        "lengthMenu": [[50, 100, 150, -1], [50, 100, 150, "All"]],
        "pageLength": 50, 
        columns: [
            { 'data': 'id' },
            { 'data': 'code' },
            { 'data': 'checklisttypename' },
            { 'data': 'checklistname' },
            { 'data': 'status' },
            {
                'data': 'id',
                render: function (data, type, row) {
                    var str = '';
                    str = str + '<i class="fas fa-edit" style="cursor:pointer" onclick="OnEdit(' + "'" + data + "'" + ')"></i>';
                    str = str + '&nbsp;&nbsp;<i class="fas fa-trash-alt" style="font-size:15px;cursor:pointer;color:red" title="Delete Entry" onclick="OnDelete(' + "'" + data + "'" + ')"></i>';
                    return str;
                }
            }
        ],
        "columnDefs": [
            { "bSortable": false, "targets": 3 },
            { "visible": false, "targets": 0 }],
        bServerSide: true,
        "order": [[2, "asc"]],
        "ajax": {
            "url": "/CheckList/CheckListList",
            "type": "POST"
        },
        fnServerParams: function (data) {
            data['order'].forEach(function (items, index) {
                data['order'][index]['column'] = data['columns'][items.column]['data'];
            });
        },
        sServerMethod: 'post',
        "sPaginationType": "full_numbers",
        'iDisplayLength': 50
    });
    HideShowAccordingToUserRights();
}

function GetDataByType(type) {

    $.ajax({
        url: '//',
        type: 'GET',
        data: { type: type },
        dataType: 'json',
        success: function (d) {
            $.each(d, function (i, data) {
                var newTr = '<tr><td><input class="chkclass" type="checkbox" checked=true style="margin-right:1rem"/></td><td class="emailid">' + data + '</td><td class="emailid">' + data + '</td></tr>';
                $('#tblEmail').append(newTr);
            });
        },
        error: function () {
            alert('Error!');
        }
    });
}
