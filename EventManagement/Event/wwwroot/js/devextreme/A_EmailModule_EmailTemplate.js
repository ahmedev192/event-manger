

$("#btnsubmit").click(function (e) {
    $("#frm").valid();
    $("#btnsubmit").prop('disabled', true);
    var valdata = $("#frm").serialize();
    $.ajax({
        url: "/EmailTemplate/Index",
        type: "POST",
        dataType: 'json',
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        data: valdata,
        success: function (Data) {
            toastr.success('Data saved successfully');
            setTimeout(function () { location.href = "/EmailTemplate/Index"; }, 1000);
        },
        error: function (Data) {
            if (Data.responseText != '""') {
                toastr.error(Data.responseText);
            }
            $("#btnsubmit").prop('disabled', false); // 
        }
    })
});
