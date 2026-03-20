
onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/CenLogin/Index"; }, 1000);
};
onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};
function onbtncancel() {
    window.location.href = "/Master/Index";
}

