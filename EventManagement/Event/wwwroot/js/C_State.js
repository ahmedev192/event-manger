onSuccess = function (successmsg) {
    toastr.success(successmsg);
    setTimeout(function () { location.href = "/CenState/List"; }, 1000);
};
onFailed = function (failuremsg) {
    toastr.error(failuremsg.responseJSON);
};
function onbtncancel() {
    window.location.href = "/CenState/List";
}

$(document).ready(function () {

    //$("#statename").ForceTextOnly();
    $("#stategstcode").ForceNumericOnly();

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

