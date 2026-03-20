

var fileData = new FormData();


onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/CenOrg/Index"; }, 1000);
};
onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};
function onbtncancel() {
    window.location.href = "/CenOrg/Index";
}


$(document).ready(function () {

    $("#username").ForceTextOnly();
    $("#usermobileno").ForceNumericOnly();


    var filepath = $("#headerimagepath").val()
    $('#image_preview').attr('src', filepath);
    
    //var filepath = $("#footerimagepath").val()
    //$('#image_preview1').attr('src', filepath);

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


function readfile(input) {

    debugger;

    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#image_preview').attr('src', e.target.result);
        }

        fileData.append("files", input.files[0]);
        reader.readAsDataURL(input.files[0]);
    }
}

$('#buttonRemove').click(function () {
    fileData.delete("files");
    $('#image_preview').attr('src', "");
});

function readfile1(input) {

    debugger;

    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#image_preview1').attr('src', e.target.result);
        }

        fileData.append("files", input.files[0]);
        reader.readAsDataURL(input.files[0]);
    }
}

$('#buttonRemove1').click(function () {
    fileData.delete("files");
    $('#image_preview1').attr('src', "");
});

function readfile2(input) {

    debugger;

    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#image_preview2').attr('src', e.target.result);
        }

        fileData.append("files", input.files[0]);
        reader.readAsDataURL(input.files[0]);
    }
}

$('#buttonRemove2').click(function () {
    fileData.delete("files");
    $('#image_preview2').attr('src', "");
});



$(function () {

    var loginGroup = "loginGroup";
    $("#btnsubmit").dxButton({
        text: "Save",
        validationGroup: loginGroup,
        onClick: function (e) {

            $("#btnsubmit").hide();

            var form_data = $('#frm').serializeArray();
            var object = {};
            $.each(form_data, function (key, input) {
                objkey = input.name;
                objval = input.value;
                object[objkey] = objval;
                object.objkey = objval;
            });


            // debugger;
            $("#btnsubmit").prop('disabled', true);

            fileData.append("id", $("#infoid").val());
            fileData.append("headerimage", $("#headerimage").val());
            fileData.append("hosplogo", $("#hosplogo").val());
            fileData.append("hosplogo1", $("#hosplogo1").val());
            $.post('/CenOrg/Index', object, function (result) {
                $.ajax({
                    url: "/CenOrg/SaveFileData",
                    type: "POST",
                    contentType: false,
                    processData: false,
                    data: fileData,
                    success: function (Data) {
                        toastr.success(Data);
                        setTimeout(function () {
                                location.href = "/CenOrg/Index";
                        }, 1000);
                    },
                    error: function (Data) {
                        if (Data.responseText != '""') {
                            toastr.error(Data.responseText);
                        }
                        $("#btnsubmit").show();
                    }
                })
            })
                .fail(function (Data) {
                    console.log(Data);
                    if (Data.responseText != '""') {
                        toastr.error(Data.responseJSON);
                        $("#btnsubmit").show();
                    }
                });
        }
    });
});

