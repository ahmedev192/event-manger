$(document).ready(function () {
    $("#password").keyup(function (event) {
        if (event.which === 13) {
            $("#loginbutton").click();
        }
    });
});

function VerifyLogin() {

    debugger;
    if ($("#username").val() == "") {
        $("#spnErrorMsg").text("Please Enter Valid Email Id");
        return;
    }
    else {
        $("#spnErrorMsg").text("");
    }
    if ($("#password").val() == "") {
        $("#spnErrorMsg").text("Please Enter Password");
        return;
    }
    else {
        $("#spnErrorMsg").text("");
    }


    $.ajax({
        url: "../CenLogin/ValidateLogin",
        data: { "EmailID": $("#username").val(), "Password": $("#password").val() },
        type: "POST",
        cache: false,
        success: function (response) {
            console.log(response.token);
            localStorage.setItem("token", response.token);
            window.location.href = "../Master/Index";
        },
        failure: function (response) {
            //alert("F2");
            //alert("fail");
        },
        error: function (response) {
            $("#spnErrorMsg").text(response.responseJSON);
        }
    });
}